\echo '1. Начало сеанса: клиент 5, место S02, тариф Дневной (Стандарт)'
SELECT start_session(5, 2, 1, 2) AS new_session;
SELECT code, status FROM workstations WHERE workstation_id = 2;
\echo '2. Повторный сеанс на том же месте (триггер должен запретить)'
SELECT start_session(7, 2, 1, 2);
\echo '3. Бронь S03 на 16.12.2026 18:30, пересекается с существующей (триггер должен запретить)'
INSERT INTO bookings (client_id, workstation_id, employee_id, start_at, end_at)
VALUES (9, 3, 2, '2026-12-16 18:30', '2026-12-16 20:00');
\echo '4. Завершение сеанса через 1 ч 40 мин: расчёт стоимости и оплата'
UPDATE sessions SET started_at = now() - INTERVAL '100 minutes' WHERE workstation_id = 2 AND ended_at IS NULL;
SELECT max(session_id) AS sid FROM sessions WHERE workstation_id = 2 \gset
CALL close_session(:sid, 'card', 2);
SELECT s.session_id, w.code, w.status, s.cost, p.amount, p.method
FROM sessions s JOIN workstations w USING (workstation_id) JOIN payments p USING (session_id)
WHERE s.session_id = (SELECT max(session_id) FROM sessions);
\echo '5. Оператор пытается удалить клиента (нет прав)'
DELETE FROM clients WHERE client_id = 45;
