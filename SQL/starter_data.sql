-- Starter dataset for local development and initial application testing.
-- Run after SQL/schema_v2.sql on a fresh hotel_booking database.
USE hotel_booking;
START TRANSACTION;

INSERT INTO settings (id, hotel_name, tax_rate) VALUES (1, 'The Hotel', 0.0500);
INSERT INTO admins (username, password_hash) VALUES ('admin', '$2y$12$ijY/mHbnPxqxNBL/6kiXL.n0Lm3oDjs0H8G8BiblUpq6QG/702LX.');

INSERT INTO rooms (room_id, room_number, room_type, capacity, price_per_night, amenities, status, image_path) VALUES
  (1, '101', 'Standard', 2, '96.00', 'Wi-Fi, TV, Queen bed', 'InService', NULL),
  (2, '102', 'Deluxe', 3, '151.00', 'Wi-Fi, TV, King bed, Mini fridge', 'InService', NULL),
  (3, '103', 'Suite', 4, '228.00', 'Wi-Fi, TV, King bed, Living area, Mini fridge', 'InService', NULL),
  (4, '104', 'Standard', 2, '117.00', 'Wi-Fi, TV, Queen bed', 'InService', NULL),
  (5, '105', 'Deluxe', 3, '139.00', 'Wi-Fi, TV, King bed, Mini fridge', 'InService', NULL),
  (6, '106', 'Suite', 4, '197.00', 'Wi-Fi, TV, King bed, Living area, Mini fridge', 'InService', NULL),
  (7, '107', 'Standard', 2, '108.00', 'Wi-Fi, TV, Queen bed', 'InService', NULL),
  (8, '108', 'Deluxe', 3, '172.00', 'Wi-Fi, TV, King bed, Mini fridge', 'InService', NULL),
  (9, '109', 'Suite', 4, '236.00', 'Wi-Fi, TV, King bed, Living area, Mini fridge', 'InService', NULL),
  (10, '110', 'Standard', 2, '99.00', 'Wi-Fi, TV, Queen bed', 'InService', NULL);

INSERT INTO customers (customer_id, full_name, email, phone) VALUES
  (1, 'Avery Martin', 'guest0001@example.com', '403-555-0001'),
  (2, 'Reese Brown', 'guest0002@example.com', '403-555-0002'),
  (3, 'Jordan Clark', 'guest0003@example.com', '403-555-0003'),
  (4, 'Cameron Miller', 'guest0004@example.com', '403-555-0004'),
  (5, 'Rowan Walker', 'guest0005@example.com', '403-555-0005'),
  (6, 'Taylor Wilson', 'guest0006@example.com', '403-555-0006'),
  (7, 'Drew Young', 'guest0007@example.com', '403-555-0007'),
  (8, 'Skyler Thomas', 'guest0008@example.com', '403-555-0008'),
  (9, 'Morgan King', 'guest0009@example.com', '403-555-0009'),
  (10, 'Sam Moore', 'guest0010@example.com', '403-555-0010'),
  (11, 'Elliot Johnson', 'guest0011@example.com', '403-555-0011'),
  (12, 'Casey Lee', 'guest0012@example.com', '403-555-0012'),
  (13, 'Parker Garcia', 'guest0013@example.com', '403-555-0013'),
  (14, 'Robin Lewis', 'guest0014@example.com', '403-555-0014'),
  (15, 'Riley Davis', 'guest0015@example.com', '403-555-0015'),
  (16, 'Quinn Hall', 'guest0016@example.com', '403-555-0016'),
  (17, 'Dakota Anderson', 'guest0017@example.com', '403-555-0017'),
  (18, 'Jamie Allen', 'guest0018@example.com', '403-555-0018'),
  (19, 'Hayden Taylor', 'guest0019@example.com', '403-555-0019'),
  (20, 'Alex Smith', 'guest0020@example.com', '403-555-0020');

INSERT INTO reservations (reservation_id, customer_id, room_id, check_in, check_out, guests, subtotal, tax_rate, tax_amount, total_price, status) VALUES
  (1, 1, 1, '2026-01-05', '2026-01-08', 1, '288.00', '0.0500', '14.40', '302.40', 'Confirmed'),
  (2, 2, 2, '2026-01-07', '2026-01-11', 2, '604.00', '0.0500', '30.20', '634.20', 'Confirmed'),
  (3, 3, 3, '2026-01-09', '2026-01-11', 1, '456.00', '0.0500', '22.80', '478.80', 'Confirmed'),
  (4, 4, 4, '2026-01-05', '2026-01-08', 2, '351.00', '0.0500', '17.55', '368.55', 'Confirmed'),
  (5, 5, 5, '2026-01-07', '2026-01-11', 1, '556.00', '0.0500', '27.80', '583.80', 'Confirmed'),
  (6, 6, 6, '2026-01-09', '2026-01-11', 2, '394.00', '0.0500', '19.70', '413.70', 'Confirmed'),
  (7, 7, 7, '2026-01-05', '2026-01-08', 1, '324.00', '0.0500', '16.20', '340.20', 'Confirmed'),
  (8, 8, 8, '2026-01-07', '2026-01-11', 2, '688.00', '0.0500', '34.40', '722.40', 'Cancelled'),
  (9, 9, 9, '2026-01-09', '2026-01-11', 1, '472.00', '0.0500', '23.60', '495.60', 'Confirmed'),
  (10, 10, 10, '2026-01-05', '2026-01-08', 2, '297.00', '0.0500', '14.85', '311.85', 'Confirmed'),
  (11, 11, 1, '2026-02-09', '2026-02-13', 1, '384.00', '0.0500', '19.20', '403.20', 'Confirmed'),
  (12, 12, 2, '2026-02-11', '2026-02-13', 2, '302.00', '0.0500', '15.10', '317.10', 'Confirmed'),
  (13, 13, 3, '2026-02-13', '2026-02-16', 1, '684.00', '0.0500', '34.20', '718.20', 'Confirmed'),
  (14, 14, 4, '2026-02-09', '2026-02-13', 2, '468.00', '0.0500', '23.40', '491.40', 'Confirmed'),
  (15, 15, 5, '2026-02-11', '2026-02-13', 1, '278.00', '0.0500', '13.90', '291.90', 'Confirmed'),
  (16, 16, 6, '2026-02-13', '2026-02-16', 2, '591.00', '0.0500', '29.55', '620.55', 'Confirmed'),
  (17, 17, 7, '2026-02-09', '2026-02-13', 1, '432.00', '0.0500', '21.60', '453.60', 'Confirmed'),
  (18, 18, 8, '2026-02-11', '2026-02-13', 2, '344.00', '0.0500', '17.20', '361.20', 'Confirmed'),
  (19, 19, 9, '2026-02-13', '2026-02-16', 1, '708.00', '0.0500', '35.40', '743.40', 'Cancelled'),
  (20, 20, 10, '2026-02-09', '2026-02-13', 2, '396.00', '0.0500', '19.80', '415.80', 'Confirmed'),
  (21, 1, 1, '2026-03-16', '2026-03-18', 1, '192.00', '0.0500', '9.60', '201.60', 'Confirmed'),
  (22, 2, 2, '2026-03-18', '2026-03-21', 2, '453.00', '0.0500', '22.65', '475.65', 'Confirmed'),
  (23, 3, 3, '2026-03-20', '2026-03-24', 1, '912.00', '0.0500', '45.60', '957.60', 'Confirmed'),
  (24, 4, 4, '2026-03-16', '2026-03-18', 2, '234.00', '0.0500', '11.70', '245.70', 'Confirmed'),
  (25, 5, 5, '2026-03-18', '2026-03-21', 1, '417.00', '0.0500', '20.85', '437.85', 'Confirmed'),
  (26, 6, 6, '2026-03-20', '2026-03-24', 2, '788.00', '0.0500', '39.40', '827.40', 'Confirmed'),
  (27, 7, 7, '2026-03-16', '2026-03-18', 1, '216.00', '0.0500', '10.80', '226.80', 'Cancelled'),
  (28, 8, 8, '2026-03-18', '2026-03-21', 2, '516.00', '0.0500', '25.80', '541.80', 'Confirmed'),
  (29, 9, 9, '2026-03-20', '2026-03-24', 1, '944.00', '0.0500', '47.20', '991.20', 'Confirmed'),
  (30, 10, 10, '2026-03-16', '2026-03-18', 2, '198.00', '0.0500', '9.90', '207.90', 'Confirmed');

COMMIT;

-- Demo administrator login: username admin / password HotelDemo2026!
-- Change this password before using the application outside a classroom demo.