DO $$
BEGIN
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'club_admin') THEN CREATE ROLE club_admin NOLOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'club_operator') THEN CREATE ROLE club_operator NOLOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'club_viewer') THEN CREATE ROLE club_viewer NOLOGIN; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'admin_ivanova') THEN CREATE ROLE admin_ivanova LOGIN PASSWORD 'Admin2026!' IN ROLE club_admin; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'operator_petrov') THEN CREATE ROLE operator_petrov LOGIN PASSWORD 'Oper2026!' IN ROLE club_operator; END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'viewer_sidorov') THEN CREATE ROLE viewer_sidorov LOGIN PASSWORD 'View2026!' IN ROLE club_viewer; END IF;
END $$;

REVOKE ALL ON DATABASE computer_club FROM PUBLIC;
REVOKE ALL ON SCHEMA public FROM PUBLIC;
REVOKE EXECUTE ON ALL FUNCTIONS IN SCHEMA public FROM PUBLIC;
REVOKE EXECUTE ON ALL PROCEDURES IN SCHEMA public FROM PUBLIC;
GRANT CONNECT ON DATABASE computer_club TO club_admin, club_operator, club_viewer;
GRANT USAGE ON SCHEMA public TO club_admin, club_operator, club_viewer;

GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO club_admin;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO club_admin;
GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO club_admin;
GRANT EXECUTE ON ALL PROCEDURES IN SCHEMA public TO club_admin;

GRANT SELECT ON zones, workstations, tariffs, employees TO club_operator;
GRANT SELECT, INSERT, UPDATE ON clients, bookings, sessions, payments TO club_operator;
GRANT UPDATE (status) ON workstations TO club_operator;
GRANT USAGE, SELECT ON SEQUENCE clients_client_id_seq, bookings_booking_id_seq,
    sessions_session_id_seq, payments_payment_id_seq TO club_operator;
GRANT SELECT ON v_workstations, v_session_history, v_daily_revenue TO club_operator;
GRANT EXECUTE ON FUNCTION start_session(INT, INT, INT, INT, INT),
    calc_session_cost(TIMESTAMP, TIMESTAMP, INT), revenue_for_period(DATE, DATE),
    status_title(VARCHAR) TO club_operator;
GRANT EXECUTE ON PROCEDURE close_session(INT, VARCHAR, INT) TO club_operator;

GRANT SELECT ON v_workstations, v_session_history, v_daily_revenue,
    zones, tariffs TO club_viewer;
GRANT EXECUTE ON FUNCTION revenue_for_period(DATE, DATE),
    status_title(VARCHAR) TO club_viewer;
