-- =====================================================================
-- Angel Liriano
-- Proyecto final: Sistema de Gestión para Panadería
-- Script de creación de la base de datos (SQL Server)
-- Ejecutar completo en SQL Server Management Studio (F5).
-- Se puede ejecutar más de una vez: no borra datos existentes.
-- =====================================================================

IF DB_ID('PanaderiaFinalDB') IS NULL
    CREATE DATABASE PanaderiaFinalDB;
GO

USE PanaderiaFinalDB;
GO

-- ---------------------- TABLAS --------------------------------------
IF OBJECT_ID('Categorias') IS NULL
    CREATE TABLE Categorias
    (
        Id     INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(50) NOT NULL CONSTRAINT UQ_Categorias_Nombre UNIQUE
    );
GO

IF OBJECT_ID('Clientes') IS NULL
    CREATE TABLE Clientes
    (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Nombre   NVARCHAR(100) NOT NULL,
        Telefono NVARCHAR(20)  NOT NULL CONSTRAINT DF_Clientes_Telefono DEFAULT '',
        Email    NVARCHAR(100) NOT NULL CONSTRAINT DF_Clientes_Email DEFAULT ''
    );
GO

-- Tipo indica la clase del producto en el programa (Pan, Bizcocho o Bebida).
-- Medida: gramos en el pan, libras en el bizcocho, mililitros en la bebida.
IF OBJECT_ID('Productos') IS NULL
    CREATE TABLE Productos
    (
        Codigo      INT IDENTITY(1,1) PRIMARY KEY,
        Tipo        NVARCHAR(20)  NOT NULL CONSTRAINT CK_Productos_Tipo CHECK (Tipo IN ('Pan', 'Bizcocho', 'Bebida')),
        Nombre      NVARCHAR(100) NOT NULL CONSTRAINT UQ_Productos_Nombre UNIQUE,
        CategoriaId INT           NOT NULL CONSTRAINT FK_Productos_Categorias REFERENCES Categorias(Id),
        Precio      DECIMAL(10,2) NOT NULL CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
        Stock       INT           NOT NULL CONSTRAINT DF_Productos_Stock DEFAULT 0 CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0),
        Medida      DECIMAL(10,2) NOT NULL CONSTRAINT CK_Productos_Medida CHECK (Medida > 0)
    );
GO

IF OBJECT_ID('Ventas') IS NULL
    CREATE TABLE Ventas
    (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Fecha     DATETIME2     NOT NULL,
        ClienteId INT           NULL CONSTRAINT FK_Ventas_Clientes REFERENCES Clientes(Id),
        Total     DECIMAL(12,2) NOT NULL CONSTRAINT CK_Ventas_Total CHECK (Total >= 0)
    );
GO

IF OBJECT_ID('DetallesVenta') IS NULL
    CREATE TABLE DetallesVenta
    (
        Id             INT IDENTITY(1,1) PRIMARY KEY,
        VentaId        INT           NOT NULL CONSTRAINT FK_Detalles_Ventas REFERENCES Ventas(Id) ON DELETE CASCADE,
        ProductoCodigo INT           NOT NULL CONSTRAINT FK_Detalles_Productos REFERENCES Productos(Codigo),
        ProductoNombre NVARCHAR(100) NOT NULL,
        Cantidad       INT           NOT NULL CONSTRAINT CK_Detalles_Cantidad CHECK (Cantidad > 0),
        PrecioUnitario DECIMAL(10,2) NOT NULL,
        Subtotal       DECIMAL(12,2) NOT NULL
    );
GO

-- ---------------------- ÍNDICES (OPTIMIZACIÓN) ----------------------
-- Aceleran las búsquedas por categoría, tipo y precio, y el historial de ventas por fecha.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Productos_CategoriaId')
    CREATE INDEX IX_Productos_CategoriaId ON Productos(CategoriaId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Productos_Tipo')
    CREATE INDEX IX_Productos_Tipo ON Productos(Tipo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Productos_Precio')
    CREATE INDEX IX_Productos_Precio ON Productos(Precio);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Ventas_Fecha')
    CREATE INDEX IX_Ventas_Fecha ON Ventas(Fecha);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Ventas_ClienteId')
    CREATE INDEX IX_Ventas_ClienteId ON Ventas(ClienteId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Detalles_VentaId')
    CREATE INDEX IX_Detalles_VentaId ON DetallesVenta(VentaId);
GO

-- ---------------------- DATOS DE PRUEBA -----------------------------
-- Solo se insertan si las tablas están vacías.
IF NOT EXISTS (SELECT 1 FROM Categorias)
BEGIN
    INSERT INTO Categorias (Nombre) VALUES (N'Panes'), (N'Bizcochos'), (N'Bebidas');
END
GO

IF NOT EXISTS (SELECT 1 FROM Productos)
BEGIN
    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Pan', N'Pan de agua', Id, 10, 200, 80 FROM Categorias WHERE Nombre = N'Panes';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Pan', N'Pan sobao', Id, 15, 150, 70 FROM Categorias WHERE Nombre = N'Panes';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Pan', N'Pan integral', Id, 25, 60, 90 FROM Categorias WHERE Nombre = N'Panes';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Bizcocho', N'Bizcocho dominicano', Id, 450, 12, 1 FROM Categorias WHERE Nombre = N'Bizcochos';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Bizcocho', N'Bizcocho de zanahoria', Id, 520, 8, 1 FROM Categorias WHERE Nombre = N'Bizcochos';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Bebida', N'Jugo de chinola', Id, 60, 40, 400 FROM Categorias WHERE Nombre = N'Bebidas';

    INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida)
    SELECT N'Bebida', N'Café con leche', Id, 50, 30, 250 FROM Categorias WHERE Nombre = N'Bebidas';
END
GO

IF NOT EXISTS (SELECT 1 FROM Clientes)
BEGIN
    INSERT INTO Clientes (Nombre, Telefono, Email) VALUES
        (N'María Fernández', N'809-555-0101', N'maria@ejemplo.com'),
        (N'Carlos Almonte',  N'829-555-0102', N''),
        (N'Colmado La Esquina', N'809-555-0103', N'');
END
GO

-- Comprobación rápida
SELECT p.Codigo, p.Tipo, p.Nombre, c.Nombre AS Categoria, p.Precio, p.Stock, p.Medida
FROM Productos p INNER JOIN Categorias c ON c.Id = p.CategoriaId
ORDER BY p.Codigo;
GO
