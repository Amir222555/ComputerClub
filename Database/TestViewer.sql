\echo 'Просмотр: отчёт о выручке доступен'
SELECT * FROM revenue_for_period('2026-12-01', '2026-12-14');
\echo 'Просмотр: персональные данные клиентов закрыты'
SELECT full_name, phone FROM clients LIMIT 3;
\echo 'Просмотр: изменение тарифов запрещено'
UPDATE tariffs SET price_per_hour = 1 WHERE tariff_id = 1;
