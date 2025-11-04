-- Script para insertar 25 registros de autos
-- Tabla: Autos

INSERT INTO dbo.Auto (Marca, Modelo, Año, TipoAuto, CantidadAsientos, Color, Vin, Precio)
VALUES
    -- Sedanes
    ('Toyota', 'Corolla', 2023, 'Sedan', 5, 'Blanco', '1HGBH41JXMN109186', 28500.00),
    ('Honda', 'Civic', 2024, 'Sedan', 5, 'Plateado', '19UUA56654A123456', 26500.00),
    ('Volkswagen', 'Jetta', 2023, 'Sedan', 5, 'Negro', 'WVWZZZ1JZ3W386752', 24900.00),
    ('Nissan', 'Sentra', 2024, 'Sedan', 5, 'Rojo', '1N4AL3AP8JC123456', 21900.00),
    ('Hyundai', 'Elantra', 2023, 'Sedan', 5, 'Azul', '5NPE34AFXKH123456', 20900.00),

    -- SUVs
    ('Toyota', 'RAV4', 2024, 'SUV', 5, 'Gris', 'JTMB1RFV8KD123456', 32900.00),
    ('Honda', 'CR-V', 2023, 'SUV', 5, 'Blanco', '5J6RM4H77KL123456', 31200.00),
    ('Ford', 'Explorer', 2024, 'SUV', 7, 'Negro', '1FM5K8D84LGA12345', 38900.00),
    ('Chevrolet', 'Equinox', 2023, 'SUV', 5, 'Plateado', '2GNAXUEV2J6123456', 27900.00),
    ('Nissan', 'Rogue', 2024, 'SUV', 5, 'Rojo', 'JN1AZ4EH8KM123456', 28900.00),

    -- Pickups
    ('Ford', 'F-150', 2024, 'Pickup', 5, 'Negro', '1FTFW1E50MFC12345', 42900.00),
    ('Chevrolet', 'Silverado', 2023, 'Pickup', 5, 'Blanco', '1GCVKREC5JZ123456', 38900.00),
    ('Ram', '1500', 2024, 'Pickup', 5, 'Gris', '1C6RRFKT7LS123456', 39900.00),
    ('Toyota', 'Tacoma', 2023, 'Pickup', 5, 'Azul', '5TFRX5GN5JX123456', 28900.00),
    ('Nissan', 'Frontier', 2024, 'Pickup', 5, 'Negro', '1N6AD0EV9KN123456', 29900.00),

    -- Hatchbacks y Compactos
    ('Volkswagen', 'Golf', 2023, 'Hatchback', 5, 'Rojo', 'WVWZZZ1KZBW386752', 24900.00),
    ('Mazda', 'Mazda3', 2024, 'Hatchback', 5, 'Blanco', 'JM1BN1U75M1123456', 23900.00),
    ('Ford', 'Focus', 2023, 'Hatchback', 5, 'Plateado', '1FADP3F22DL123456', 21900.00),
    ('Hyundai', 'i30', 2024, 'Hatchback', 5, 'Negro', 'KMHDN45D5FU123456', 19900.00),

    -- Deportivos y Lujo
    ('BMW', 'M4', 2024, 'Coupe', 4, 'Negro', 'WBS3R9C59EK123456', 78900.00),
    ('Mercedes-Benz', 'C-Class', 2023, 'Sedan', 5, 'Plateado', 'WDDWF4KB3NR123456', 44900.00),
    ('Audi', 'A4', 2024, 'Sedan', 5, 'Blanco', 'WAUZZZ8K4KA123456', 41900.00),
    ('Lexus', 'ES', 2023, 'Sedan', 5, 'Negro', 'JTHBK1EG9D2123456', 42900.00),

    -- Compactos Económicos
    ('Kia', 'Rio', 2024, 'Sedan', 5, 'Azul', 'KNAFX4A66E5123456', 17900.00),
    ('Mitsubishi', 'Mirage', 2023, 'Hatchback', 5, 'Rojo', 'JA4AZ3A38PZ123456', 15900.00);

