\pset footer off
\echo '1. Поиск: свободные места зоны VIP, сортировка по коду'
SELECT code, zone, gpu, monitor_hz FROM v_workstations WHERE status = 'free' AND zone = 'VIP' ORDER BY code;
\echo '2. Фильтрация: история сеансов клиента по номеру телефона'
SELECT s.session_id, w.code AS workstation, t.name AS tariff, to_char(s.started_at, 'DD.MM.YYYY HH24:MI') AS started, s.cost
FROM sessions s JOIN clients c USING (client_id) JOIN workstations w USING (workstation_id) JOIN tariffs t USING (tariff_id)
WHERE c.phone = '+79292908793' ORDER BY s.started_at DESC LIMIT 5;
\echo '3. Сортировка: топ-5 клиентов по сумме оплат за декабрь'
SELECT c.full_name, count(*) AS visits, sum(p.amount) AS total
FROM payments p JOIN sessions s USING (session_id) JOIN clients c USING (client_id)
WHERE p.paid_at >= '2026-12-01' GROUP BY c.full_name ORDER BY total DESC LIMIT 5;
\echo '4. Выручка за период 01.12.2026-14.12.2026 по зонам'
SELECT * FROM revenue_for_period('2026-12-01', '2026-12-14');
