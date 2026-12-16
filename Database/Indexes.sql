CREATE INDEX IF NOT EXISTS ix_bookings_ws_time ON bookings (workstation_id, start_at, end_at);
CREATE INDEX IF NOT EXISTS ix_bookings_client ON bookings (client_id);
CREATE INDEX IF NOT EXISTS ix_sessions_started ON sessions (started_at);
CREATE INDEX IF NOT EXISTS ix_sessions_client ON sessions (client_id);
CREATE INDEX IF NOT EXISTS ix_sessions_open ON sessions (workstation_id) WHERE ended_at IS NULL;
CREATE INDEX IF NOT EXISTS ix_payments_paid ON payments (paid_at);
CREATE INDEX IF NOT EXISTS ix_clients_name ON clients (lower(full_name));
