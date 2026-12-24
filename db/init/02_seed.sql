-- Демонстрационные данные (те же, что в Database.Seed приложения AutoSalesApp).

INSERT INTO "Producer" ("CompanyCode", "CompanyName", "Phone", "Email", "Website")
VALUES ('APL', 'АвтоПлюс', '+7 (911) 234-56-78', 'info@autoplus.ru', 'autoplus.ru'),
       ('GDK', 'ГолдКар', '+7 (812) 456-78-90', 'sales@goldcar.com', 'goldcar.com');

INSERT INTO "Client" ("FIO", "Phone", "Address")
VALUES ('Иванов И. П.', '+7 (900) 100-10-20', 'ул. Ленина, 10'),
       ('Петрова А. С.', '+7 (911) 234-56-78', 'пр. Мира, 5'),
       ('Сидоров В. А.', '+7 (922) 345-67-89', 'ул. Гагарина, 3'),
       ('Кузьмина О. Н.', '+7 (933) 456-78-90', 'ул. Октябрьская, 15'),
       ('Громов С. В.', '+7 (944) 567-89-01', 'ул. Победы, 22');

INSERT INTO "Model" ("ModelCode", "ModelName", "Color", "Upholstery", "MotorPower", "DoorCount", "Transmission")
VALUES ('CAM001', 'Toyota Camry', 'Чёрный', 'кожа', '150/200 кВт', 4, 'автоматическая'),
       ('COR002', 'Toyota Corolla', 'Белый', 'ткань', '90/120 кВт', 4, 'механическая'),
       ('BMW003', 'BMW X5', 'Синий', 'кожа', '200/300 кВт', 5, 'автоматическая'),
       ('AUD004', 'Audi A6', 'Серый', 'кожа', '180/250 кВт', 4, 'автоматическая'),
       ('KIA005', 'Kia Rio', 'Красный', 'ткань', '74/100 кВт', 4, 'механическая'),
       ('HYU006', 'Hyundai Tucson', 'Белый', 'кожа', '130/180 кВт', 5, 'автоматическая');

INSERT INTO "PriceList" ("ModelId", "YearOfManufacture", "Price", "PrepCost", "TransportCost")
SELECT m."ModelId", p."YearOfManufacture", p."Price", p."PrepCost", p."TransportCost"
FROM (VALUES ('CAM001', 2023, 25000.00, 800.00, 1200.00),
             ('COR002', 2024, 18000.00, 500.00, 900.00),
             ('BMW003', 2023, 55000.00, 1500.00, 2500.00),
             ('AUD004', 2022, 43000.00, 1000.00, 1800.00),
             ('KIA005', 2024, 12500.00, 300.00, 700.00),
             ('HYU006', 2024, 22000.00, 600.00, 1300.00))
         AS p ("ModelCode", "YearOfManufacture", "Price", "PrepCost", "TransportCost")
         JOIN "Model" m ON m."ModelCode" = p."ModelCode";

INSERT INTO "Offer" ("ProducerId", "ModelId")
SELECT pr."ProducerId", m."ModelId"
FROM (VALUES ('APL', 'CAM001'),
             ('APL', 'COR002'),
             ('APL', 'BMW003'),
             ('GDK', 'AUD004'),
             ('GDK', 'KIA005'),
             ('GDK', 'HYU006'))
         AS o ("CompanyCode", "ModelCode")
         JOIN "Producer" pr ON pr."CompanyCode" = o."CompanyCode"
         JOIN "Model" m ON m."ModelCode" = o."ModelCode";

INSERT INTO "Order" ("OrderNumber", "ClientId", "ModelId", "OrderDate", "TotalCost")
SELECT 'Д001', c."ClientId", m."ModelId", timestamp '2025-01-15 00:00:00',
       pl."Price" + pl."PrepCost" + pl."TransportCost"
FROM "Client" c,
     "Model" m
         JOIN "PriceList" pl ON pl."ModelId" = m."ModelId"
WHERE c."FIO" = 'Петрова А. С.'
  AND m."ModelCode" = 'CAM001';

-- Сдвигаем identity-последовательности за пределы вставленных значений.
SELECT setval(pg_get_serial_sequence('"Producer"', 'ProducerId'), (SELECT max("ProducerId") FROM "Producer"));
SELECT setval(pg_get_serial_sequence('"Model"', 'ModelId'), (SELECT max("ModelId") FROM "Model"));
SELECT setval(pg_get_serial_sequence('"Client"', 'ClientId'), (SELECT max("ClientId") FROM "Client"));
SELECT setval(pg_get_serial_sequence('"PriceList"', 'PriceId'), (SELECT max("PriceId") FROM "PriceList"));
SELECT setval(pg_get_serial_sequence('"Order"', 'OrderId'), (SELECT max("OrderId") FROM "Order"));
SELECT setval(pg_get_serial_sequence('"Offer"', 'OfferId'), (SELECT max("OfferId") FROM "Offer"));
