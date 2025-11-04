-- =========================================================
-- CREACIÓN DE BASE DE DATOS PARA LA PRUEBA TÉCNICA
-- =========================================================
-- Nombre: EvaluacionTecnica
-- Descripción: Base de datos para el CRUD de Autos
-- Autor: Alain Navarro
-- Fecha: 03-11-2025
-- =========================================================

-- 1️ Crear la base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EvaluacionTecnica')
BEGIN
    CREATE DATABASE EvaluacionTecnica;
    PRINT 'Base de datos EvaluacionTecnica creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos EvaluacionTecnica ya existe.';
END
GO

-- 2️ Usar la base de datos recién creada
USE EvaluacionTecnica;
GO

-- 3️ Crear la tabla Autos
IF OBJECT_ID('dbo.Auto', 'U') IS NOT NULL
    DROP TABLE dbo.Autos;
GO

CREATE TABLE dbo.Auto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Marca NVARCHAR(100) NOT NULL,
    Modelo NVARCHAR(100) NOT NULL,
    Año SMALLINT NOT NULL,
    TipoAuto NVARCHAR(50) NULL,         -- ej. Sedan, SUV, Hatchback
    CantidadAsientos SMALLINT NULL,
    Color NVARCHAR(50) NULL,
    Vin NVARCHAR(50) NULL,              -- opcional: número de chasis
    Precio DECIMAL(12,2) NULL,          -- opcional
    CreatedAt DATETIME2 DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSDATETIME()
);
GO


-- 4 Insertar algunos datos iniciales (opcional)
INSERT INTO dbo.Auto (Marca, Modelo, Año, TipoAuto, CantidadAsientos, Color, Vin, Precio)
VALUES
('Toyota', 'Corolla', 2022, 'Sedan', 5, 'Blanco', 'JT123456789', 25000),
('Honda', 'Civic', 2021, 'Sedan', 5, 'Negro', 'HC987654321', 27000),
('Kia', 'Sportage', 2023, 'SUV', 5, 'Rojo', 'KS192837465', 32000);
GO

-- 5 Verificar contenido
SELECT * FROM dbo.Auto;
GO