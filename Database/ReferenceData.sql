INSERT INTO zones (name, description) VALUES
('Стандарт', 'Основной зал, мониторы 144 Гц'),
('VIP', 'Отдельная комната, мониторы 240 Гц'),
('Буткемп', 'Комната для команды из 5 игроков');
INSERT INTO workstations (code, zone_id, cpu, gpu, monitor_hz) VALUES
('S01', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S02', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S03', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S04', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S05', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S06', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S07', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S08', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S09', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S10', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S11', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('S12', 1, 'Intel Core i5-12400F', 'GeForce RTX 3060', 144),
('V01', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('V02', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('V03', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('V04', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('V05', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('V06', 2, 'Intel Core i7-13700F', 'GeForce RTX 4070', 240),
('B01', 3, 'AMD Ryzen 7 7800X3D', 'GeForce RTX 4070 Super', 240),
('B02', 3, 'AMD Ryzen 7 7800X3D', 'GeForce RTX 4070 Super', 240),
('B03', 3, 'AMD Ryzen 7 7800X3D', 'GeForce RTX 4070 Super', 240),
('B04', 3, 'AMD Ryzen 7 7800X3D', 'GeForce RTX 4070 Super', 240),
('B05', 3, 'AMD Ryzen 7 7800X3D', 'GeForce RTX 4070 Super', 240);
INSERT INTO tariffs (name, zone_id, price_per_hour, is_night) VALUES
('Дневной', 1, 120, FALSE),
('Ночной', 1, 90, TRUE),
('Дневной', 2, 200, FALSE),
('Ночной', 2, 150, TRUE),
('Дневной', 3, 180, FALSE),
('Ночной', 3, 140, TRUE);
INSERT INTO employees (full_name, position, phone, db_login, hired_at) VALUES
('Иванова Мария Сергеевна', 'administrator', '+79170000101', 'admin_ivanova', '2026-09-01'),
('Петров Алексей Игоревич', 'operator', '+79170000102', 'operator_petrov', '2026-09-01'),
('Сидоров Павел Андреевич', 'manager', '+79170000103', 'viewer_sidorov', '2026-09-01'),
('Гайнутдинова Лилия Ринатовна', 'operator', '+79170000104', NULL, '2026-09-01');
