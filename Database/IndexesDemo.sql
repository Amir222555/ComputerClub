\pset footer off
\echo 'Индексы базы данных'
SELECT tablename AS "Таблица", indexname AS "Индекс", indexdef AS "Определение" FROM pg_indexes WHERE schemaname = 'public' AND indexname LIKE 'ix_%' ORDER BY 1, 2;
\echo 'План запроса поиска брони места с использованием индекса'
SET enable_seqscan = off;
EXPLAIN SELECT * FROM bookings WHERE workstation_id = 3 AND start_at >= '2026-12-16';
