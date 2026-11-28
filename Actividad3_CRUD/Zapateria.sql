-- Actividad 3: CRUD - Base de datos de la zapatería
-- Ejecutar en SQL Server Management Studio (SSMS)

CREATE DATABASE Zapateria;
GO

USE Zapateria;
GO

CREATE TABLE Cliente (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Dni VARCHAR(20) NOT NULL,
    Nombre VARCHAR(60) NOT NULL,
    Apellidos VARCHAR(80) NOT NULL,
    FechaNacimiento DATE NULL,
    Telefono VARCHAR(20) NULL,
    Email VARCHAR(80) NULL
);

CREATE TABLE Proveedor (
    IdProveedor INT IDENTITY(1,1) PRIMARY KEY,
    Nif VARCHAR(20) NOT NULL,
    Nombre VARCHAR(80) NOT NULL,
    Direccion VARCHAR(120) NULL
);

CREATE TABLE Producto (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(80) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    IdProveedor INT NOT NULL,
    CONSTRAINT FK_Producto_Proveedor FOREIGN KEY (IdProveedor) REFERENCES Proveedor(IdProveedor)
);

CREATE TABLE Compra (
    IdCompra INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL,
    IdProducto INT NOT NULL,
    Fecha DATE NOT NULL DEFAULT GETDATE(),
    Cantidad INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Compra_Cliente FOREIGN KEY (IdCliente) REFERENCES Cliente(IdCliente),
    CONSTRAINT FK_Compra_Producto FOREIGN KEY (IdProducto) REFERENCES Producto(IdProducto)
);
GO
