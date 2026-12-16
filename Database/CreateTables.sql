SET client_min_messages = warning;
DROP TABLE IF EXISTS payments, sessions, bookings, clients, employees, tariffs, workstations, zones CASCADE;

CREATE TABLE zones (
    zone_id      SERIAL PRIMARY KEY,
    name         VARCHAR(50)  NOT NULL UNIQUE,
    description  VARCHAR(200)
);

CREATE TABLE workstations (
    workstation_id SERIAL PRIMARY KEY,
    code           VARCHAR(10) NOT NULL UNIQUE,
    zone_id        INT NOT NULL REFERENCES zones(zone_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    cpu            VARCHAR(60) NOT NULL,
    gpu            VARCHAR(60) NOT NULL,
    monitor_hz     SMALLINT NOT NULL CHECK (monitor_hz BETWEEN 60 AND 360),
    status         VARCHAR(10) NOT NULL DEFAULT 'free'
                   CHECK (status IN ('free', 'busy', 'reserved', 'repair'))
);

CREATE TABLE tariffs (
    tariff_id      SERIAL PRIMARY KEY,
    name           VARCHAR(50) NOT NULL,
    zone_id        INT NOT NULL REFERENCES zones(zone_id) ON UPDATE CASCADE ON DELETE CASCADE,
    price_per_hour NUMERIC(8,2) NOT NULL CHECK (price_per_hour > 0),
    is_night       BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (zone_id, name)
);

CREATE TABLE clients (
    client_id     SERIAL PRIMARY KEY,
    full_name     VARCHAR(100) NOT NULL,
    phone         VARCHAR(16)  NOT NULL UNIQUE CHECK (phone ~ '^\+7[0-9]{10}$'),
    email         VARCHAR(100) UNIQUE,
    birth_date    DATE NOT NULL CHECK (birth_date <= CURRENT_DATE - INTERVAL '14 years'),
    registered_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE employees (
    employee_id SERIAL PRIMARY KEY,
    full_name   VARCHAR(100) NOT NULL,
    position    VARCHAR(30)  NOT NULL CHECK (position IN ('administrator', 'operator', 'manager')),
    phone       VARCHAR(16)  NOT NULL UNIQUE,
    db_login    VARCHAR(30)  UNIQUE,
    hired_at    DATE NOT NULL DEFAULT CURRENT_DATE
);

CREATE TABLE bookings (
    booking_id     SERIAL PRIMARY KEY,
    client_id      INT NOT NULL REFERENCES clients(client_id) ON DELETE CASCADE,
    workstation_id INT NOT NULL REFERENCES workstations(workstation_id) ON DELETE CASCADE,
    employee_id    INT REFERENCES employees(employee_id) ON DELETE SET NULL,
    start_at       TIMESTAMP NOT NULL,
    end_at         TIMESTAMP NOT NULL,
    status         VARCHAR(10) NOT NULL DEFAULT 'active'
                   CHECK (status IN ('active', 'completed', 'cancelled')),
    created_at     TIMESTAMP NOT NULL DEFAULT now(),
    CHECK (end_at > start_at)
);

CREATE TABLE sessions (
    session_id     SERIAL PRIMARY KEY,
    client_id      INT NOT NULL REFERENCES clients(client_id) ON DELETE RESTRICT,
    workstation_id INT NOT NULL REFERENCES workstations(workstation_id) ON DELETE RESTRICT,
    tariff_id      INT NOT NULL REFERENCES tariffs(tariff_id) ON DELETE RESTRICT,
    employee_id    INT REFERENCES employees(employee_id) ON DELETE SET NULL,
    booking_id     INT REFERENCES bookings(booking_id) ON DELETE SET NULL,
    started_at     TIMESTAMP NOT NULL DEFAULT now(),
    ended_at       TIMESTAMP,
    cost           NUMERIC(10,2),
    CHECK (ended_at IS NULL OR ended_at > started_at)
);

CREATE TABLE payments (
    payment_id  SERIAL PRIMARY KEY,
    session_id  INT NOT NULL REFERENCES sessions(session_id) ON DELETE CASCADE,
    employee_id INT REFERENCES employees(employee_id) ON DELETE SET NULL,
    amount      NUMERIC(10,2) NOT NULL CHECK (amount > 0),
    method      VARCHAR(10) NOT NULL CHECK (method IN ('cash', 'card', 'sbp')),
    paid_at     TIMESTAMP NOT NULL DEFAULT now()
);
