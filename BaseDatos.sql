-- ============================================
--   ELECTROHOGAR - Script de Base de Datos
--   MySQL Workbench
-- ============================================
 
CREATE DATABASE IF NOT EXISTS ElectroHogar;
 
USE ElectroHogar;
 
CREATE TABLE Sucursal (
    Id     INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL
);
 
INSERT INTO Sucursal (Nombre) VALUES ('Centro');  -- Id = 1
INSERT INTO Sucursal (Nombre) VALUES ('Norte');   -- Id = 2
 
CREATE TABLE Producto (
    Id         INT            NOT NULL AUTO_INCREMENT PRIMARY KEY,
    Codigo     INT            NOT NULL,
    Nombre     VARCHAR(150)   NOT NULL,
    Precio     DECIMAL(12,2)  NOT NULL,
    Stock      INT            NOT NULL DEFAULT 0,
    Tipo       VARCHAR(20)    NOT NULL,   -- 'Televisor' | 'Heladera' | 'Lavarropas'
    SucursalId INT            NOT NULL,
    FOREIGN KEY (SucursalId) REFERENCES Sucursal(Id),
    UNIQUE (Codigo, SucursalId)           -- código único por sucursal
);
 
CREATE TABLE Televisor (
    ProductoId   INT         NOT NULL PRIMARY KEY,
    Pulgadas     INT         NOT NULL,
    TipoPantalla VARCHAR(10) NOT NULL,
    FOREIGN KEY (ProductoId) REFERENCES Producto(Id) ON DELETE CASCADE
);
 
CREATE TABLE Heladera (
    ProductoId INT         NOT NULL PRIMARY KEY,
    CapacidadL INT         NOT NULL,
    Tipo       VARCHAR(20) NOT NULL,
    FOREIGN KEY (ProductoId) REFERENCES Producto(Id) ON DELETE CASCADE
);
 
CREATE TABLE Lavarropas (
    ProductoId INT         NOT NULL PRIMARY KEY,
    Carga      INT         NOT NULL,
    Tipo       VARCHAR(20) NOT NULL,
    FOREIGN KEY (ProductoId) REFERENCES Producto(Id) ON DELETE CASCADE
);
 
CREATE TABLE Venta (
    Id         INT            NOT NULL AUTO_INCREMENT PRIMARY KEY,
    SucursalId INT            NOT NULL,
    Fecha      DATETIME       NOT NULL DEFAULT NOW(),
    Total      DECIMAL(12,2)  NOT NULL,
    FOREIGN KEY (SucursalId) REFERENCES Sucursal(Id)
);
 
CREATE TABLE DetalleVenta (
    Id             INT            NOT NULL AUTO_INCREMENT PRIMARY KEY,
    VentaId        INT            NOT NULL,
    ProductoId     INT            NOT NULL,
    Cantidad       INT            NOT NULL,
    PrecioUnitario DECIMAL(12,2)  NOT NULL,
    FOREIGN KEY (VentaId)    REFERENCES Venta(Id),
    FOREIGN KEY (ProductoId) REFERENCES Producto(Id)
);