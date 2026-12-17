\pset footer off
\echo 'Активные подключения к серверу'
SELECT pid, usename, datname, client_addr, state, to_char(backend_start, 'HH24:MI:SS') AS started FROM pg_stat_activity WHERE datname IS NOT NULL ORDER BY backend_start;
\echo 'Статистика базы computer_club'
SELECT numbackends, xact_commit, xact_rollback, blks_read, blks_hit, round(100.0 * blks_hit / NULLIF(blks_hit + blks_read, 0), 1) AS cache_hit_pct, pg_size_pretty(pg_database_size(datname)) AS size FROM pg_stat_database WHERE datname = 'computer_club';
\echo 'Состояние таблиц и автоочистки'
SELECT relname, n_live_tup, n_dead_tup, to_char(last_autoanalyze, 'DD.MM HH24:MI') AS autoanalyze, to_char(last_vacuum, 'DD.MM HH24:MI') AS vacuum FROM pg_stat_user_tables ORDER BY relname;
