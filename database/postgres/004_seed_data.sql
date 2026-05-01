insert into operators (id, name, settlement_account, support_email) values
('OP-METRO', 'Metro Operator', 'SETTLE-METRO', 'support@metro.example'),
('OP-BUS', 'City Bus Company', 'SETTLE-BUS', 'support@bus.example');

insert into routes (id, city_id, operator_id, mode, short_name, display_name, is_active) values
('LINE-M2', 'CPH', 'OP-METRO', 'metro', 'M2', 'M2 Vanløse - Copenhagen Airport', true),
('LINE-5C', 'CPH', 'OP-BUS', 'bus', '5C', '5C Herlev Hospital - Copenhagen Airport', true);

insert into stops (id, city_id, name, latitude, longitude) values
('STOP-NORREPORT', 'CPH', 'Nørreport', 55.6839, 12.5715),
('STOP-AIRPORT', 'CPH', 'Copenhagen Airport', 55.6281, 12.6494),
('STOP-CITYHALL', 'CPH', 'Rådhuspladsen', 55.6761, 12.5683);

insert into route_stops (route_id, stop_id, sequence, default_travel_minutes_from_previous) values
('LINE-M2', 'STOP-NORREPORT', 10, 0),
('LINE-M2', 'STOP-AIRPORT', 20, 16),
('LINE-5C', 'STOP-CITYHALL', 10, 0),
('LINE-5C', 'STOP-AIRPORT', 20, 32);

insert into vehicles (id, operator_id, vehicle_number, mode, capacity) values
('VEH-M2-001', 'OP-METRO', 'M2-001', 'metro', 160),
('VEH-M2-002', 'OP-METRO', 'M2-002', 'metro', 160),
('VEH-5C-041', 'OP-BUS', '5C-041', 'bus', 75);

insert into products (id, city_id, product_code, name, valid_minutes, price, currency, is_active) values
('PROD-CPH-2Z', 'CPH', 'TWO_ZONE_90', 'Two-zone ticket, 90 minutes', 90, 36.0, 'DKK', true),
('PROD-CPH-CITYPASS', 'CPH', 'CITY_PASS_24H', 'City pass, 24 hours', 1440, 90.0, 'DKK', true);

insert into users (id, email, full_name, phone_number) values
('USER-ALICE', 'alice@example.test', 'Alice Demo', '+4500000000'),
('USER-BOB', 'bob@example.test', 'Bob Demo', '+4500000001');

insert into trips (id, route_id, vehicle_id, service_date, scheduled_departure_utc, scheduled_arrival_utc, direction, capacity, reserved_seats, status) values
('TRIP-M2-20260429-0800', 'LINE-M2', 'VEH-M2-001', '2026-04-29', '2026-04-29T06:00:00Z', '2026-04-29T06:16:00Z', 'outbound', 160, 0, 'Scheduled'),
('TRIP-M2-20260429-0804', 'LINE-M2', 'VEH-M2-002', '2026-04-29', '2026-04-29T06:04:00Z', '2026-04-29T06:20:00Z', 'outbound', 160, 0, 'Scheduled'),
('TRIP-5C-20260429-0810', 'LINE-5C', 'VEH-5C-041', '2026-04-29', '2026-04-29T06:10:00Z', '2026-04-29T06:42:00Z', 'outbound', 75, 0, 'Scheduled');
