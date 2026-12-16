CREATE TEMP TABLE clients_stage (full_name TEXT, phone TEXT, email TEXT, birth_date TEXT, registered_at TEXT);
\copy clients_stage FROM '../Import/Clients.csv' WITH (FORMAT csv, DELIMITER ';', HEADER true, ENCODING 'UTF8')
INSERT INTO clients (full_name, phone, email, birth_date, registered_at)
SELECT trim(full_name), trim(phone), NULLIF(trim(email), ''),
       to_date(birth_date, 'DD.MM.YYYY'), to_timestamp(registered_at, 'DD.MM.YYYY HH24:MI')
FROM clients_stage
ON CONFLICT (phone) DO NOTHING;
SELECT count(*) AS imported_clients FROM clients;
