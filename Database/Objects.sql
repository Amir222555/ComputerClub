SET client_min_messages = warning;
CREATE OR REPLACE FUNCTION calc_session_cost(p_started TIMESTAMP, p_ended TIMESTAMP, p_tariff INT)
RETURNS NUMERIC AS $$
DECLARE
    v_price NUMERIC;
    v_minutes NUMERIC;
BEGIN
    SELECT price_per_hour INTO v_price FROM tariffs WHERE tariff_id = p_tariff;
    IF v_price IS NULL THEN
        RAISE EXCEPTION 'Тариф % не найден', p_tariff;
    END IF;
    v_minutes := CEIL(EXTRACT(EPOCH FROM (p_ended - p_started)) / 60 / 15) * 15;
    RETURN ROUND(v_minutes / 60 * v_price, 2);
END;
$$ LANGUAGE plpgsql STABLE;

CREATE OR REPLACE FUNCTION trg_bookings_check_overlap() RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'active' AND EXISTS (
        SELECT 1 FROM bookings b
        WHERE b.workstation_id = NEW.workstation_id
          AND b.status = 'active'
          AND b.booking_id <> COALESCE(NEW.booking_id, -1)
          AND b.start_at < NEW.end_at
          AND NEW.start_at < b.end_at
    ) THEN
        RAISE EXCEPTION 'Место % уже забронировано на это время',
            (SELECT code FROM workstations WHERE workstation_id = NEW.workstation_id)
            USING ERRCODE = 'exclusion_violation';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS bookings_check_overlap ON bookings;
CREATE TRIGGER bookings_check_overlap
    BEFORE INSERT OR UPDATE ON bookings
    FOR EACH ROW EXECUTE FUNCTION trg_bookings_check_overlap();

CREATE OR REPLACE FUNCTION trg_sessions_start() RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM sessions WHERE workstation_id = NEW.workstation_id AND ended_at IS NULL) THEN
        RAISE EXCEPTION 'Место % уже занято, сеанс не завершён', (SELECT code FROM workstations WHERE workstation_id = NEW.workstation_id);
    END IF;
    IF (SELECT status FROM workstations WHERE workstation_id = NEW.workstation_id) = 'repair' THEN
        RAISE EXCEPTION 'Место % находится в ремонте', (SELECT code FROM workstations WHERE workstation_id = NEW.workstation_id);
    END IF;
    UPDATE workstations SET status = 'busy' WHERE workstation_id = NEW.workstation_id;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS sessions_start ON sessions;
CREATE TRIGGER sessions_start
    BEFORE INSERT ON sessions
    FOR EACH ROW WHEN (NEW.ended_at IS NULL)
    EXECUTE FUNCTION trg_sessions_start();

CREATE OR REPLACE FUNCTION trg_sessions_finish() RETURNS TRIGGER AS $$
BEGIN
    NEW.cost := calc_session_cost(NEW.started_at, NEW.ended_at, NEW.tariff_id);
    UPDATE workstations SET status = 'free' WHERE workstation_id = NEW.workstation_id;
    IF NEW.booking_id IS NOT NULL THEN
        UPDATE bookings SET status = 'completed' WHERE booking_id = NEW.booking_id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS sessions_finish ON sessions;
CREATE TRIGGER sessions_finish
    BEFORE UPDATE OF ended_at ON sessions
    FOR EACH ROW WHEN (OLD.ended_at IS NULL AND NEW.ended_at IS NOT NULL)
    EXECUTE FUNCTION trg_sessions_finish();

CREATE OR REPLACE FUNCTION start_session(p_client INT, p_workstation INT, p_tariff INT, p_employee INT, p_booking INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v_id INT;
BEGIN
    INSERT INTO sessions (client_id, workstation_id, tariff_id, employee_id, booking_id)
    VALUES (p_client, p_workstation, p_tariff, p_employee, p_booking)
    RETURNING session_id INTO v_id;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE PROCEDURE close_session(p_session INT, p_method VARCHAR, p_employee INT)
LANGUAGE plpgsql AS $$
DECLARE
    v_cost NUMERIC;
BEGIN
    UPDATE sessions SET ended_at = now()
    WHERE session_id = p_session AND ended_at IS NULL
    RETURNING cost INTO v_cost;
    IF v_cost IS NULL THEN
        RAISE EXCEPTION 'Сеанс % не найден или уже завершён', p_session;
    END IF;
    INSERT INTO payments (session_id, employee_id, amount, method) VALUES (p_session, p_employee, v_cost, p_method);
END;
$$;

CREATE OR REPLACE VIEW v_workstations AS
SELECT w.workstation_id, w.code, z.name AS zone, w.cpu, w.gpu, w.monitor_hz, w.status,
       (SELECT min(b.start_at) FROM bookings b
         WHERE b.workstation_id = w.workstation_id AND b.status = 'active' AND b.end_at > now()) AS next_booking
FROM workstations w JOIN zones z ON z.zone_id = w.zone_id;

CREATE OR REPLACE VIEW v_session_history AS
SELECT s.session_id, c.full_name AS client, w.code AS workstation, t.name AS tariff,
       s.started_at, s.ended_at, s.cost, e.full_name AS employee
FROM sessions s
JOIN clients c ON c.client_id = s.client_id
JOIN workstations w ON w.workstation_id = s.workstation_id
JOIN tariffs t ON t.tariff_id = s.tariff_id
LEFT JOIN employees e ON e.employee_id = s.employee_id;

CREATE OR REPLACE VIEW v_daily_revenue AS
SELECT paid_at::date AS day, count(*) AS payments, sum(amount) AS revenue
FROM payments GROUP BY paid_at::date;

CREATE OR REPLACE FUNCTION revenue_for_period(p_from DATE, p_to DATE)
RETURNS TABLE(zone VARCHAR, sessions_count BIGINT, revenue NUMERIC) AS $$
    SELECT z.name, count(p.payment_id), COALESCE(sum(p.amount), 0)
    FROM zones z
    LEFT JOIN workstations w ON w.zone_id = z.zone_id
    LEFT JOIN sessions s ON s.workstation_id = w.workstation_id
    LEFT JOIN payments p ON p.session_id = s.session_id AND p.paid_at::date BETWEEN p_from AND p_to
    GROUP BY z.name ORDER BY 3 DESC;
$$ LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public;

CREATE OR REPLACE FUNCTION status_title(p_status VARCHAR) RETURNS VARCHAR AS $$
    SELECT CASE p_status
        WHEN 'free' THEN 'свободно'
        WHEN 'busy' THEN 'занято'
        WHEN 'reserved' THEN 'забронировано'
        WHEN 'repair' THEN 'в ремонте'
        WHEN 'active' THEN 'активна'
        WHEN 'completed' THEN 'завершена'
        WHEN 'cancelled' THEN 'отменена'
        ELSE p_status END;
$$ LANGUAGE sql IMMUTABLE;
