--1. Creamos base de datos
CREATE DATABASE INVENTARIO
go
--2. Usuamos base de datos
USE INVENTARIO
GO
--3. Creamos la tabla Vehiculos como tabla principal
CREATE TABLE Vehiculos (
    VehiculoID INT IDENTITY(1,1) PRIMARY KEY,
    MarcaID INT,
    ModeloID INT,
    Año INT,
    Existencias Int,
    Transmision VARCHAR(50),
    Precio DECIMAL(10, 2),
    Color VARCHAR(20),
    Caracteristicas_Adicionales VARCHAR(200),
	ProveedorID INT,
    FOREIGN KEY (MarcaID) REFERENCES Marcas(MarcaID),
    FOREIGN KEY (ModeloID) REFERENCES Modelos(ModeloID)
);
go

--Esta tabla se crea para llamar los proveedores y vehiculos
CREATE TABLE VehiculosProveedores (
    VehiculoProveedorID INT IDENTITY(1,1) PRIMARY KEY,
    VehiculoID INT,
    ProveedorID INT,
    FOREIGN KEY (VehiculoID) REFERENCES Vehiculos(VehiculoID),
    FOREIGN KEY (ProveedorID) REFERENCES Proveedores(ProveedorID)
);



-- 4.Creamos la tabla Marcas enlazada a la tabla Vehiculos
CREATE TABLE Marcas (
MarcaID INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50)
);
go
--5.Creamos la tabla Modelos enlazada a la tabla Vehiculos

CREATE TABLE Modelos ( 
ModeloID INT IDENTITY(1,1) PRIMARY KEY, 
MarcaID INT, 
Nombre VARCHAR(50), 
FOREIGN KEY (MarcaID) REFERENCES Marcas(MarcaID)
);
go
--6.Creamos la tabla Usuarios para los roles

CREATE TABLE Usuarios (
    UsuarioID INT PRIMARY KEY,
    Nombre_Usuario VARCHAR(50) NOT NULL UNIQUE,
    Contraseña VARCHAR(100) NOT NULL,
    Rol VARCHAR(50) NOT NULL CHECK (Rol IN ('Administrador', 'Vendedor', 'Tecnico', 'Cliente')),
    Fecha_Creacion DATETIME DEFAULT GETDATE()
);
go

-- 7. Creamos la tabla Mantenimientos.
CREATE TABLE Mantenimientos (
    MantenimientoID INT PRIMARY KEY,
    VehiculoID INT,
    Fecha_Mantenimiento DATE,
    Descripcion VARCHAR(200),
    UsuarioID INT,
    FOREIGN KEY (VehiculoID) REFERENCES Vehiculos(VehiculoID),
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);
go

-- 8. Creamos la tabla Proveedores

CREATE TABLE Proveedores (
    ProveedorID INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(50),
    Contacto VARCHAR(100)
);
go



--9. Creamos la tabla Clientes
CREATE TABLE Clientes ( 
    ClienteID INT identity PRIMARY KEY,
    Nombre VARCHAR(50),
    Apellido VARCHAR(50),
    Email VARCHAR(100),
    Telefono VARCHAR(20)
);
go
select*from Clientes
--10. Creamos la tabla Ventas
CREATE TABLE Ventas (
    VentaID INT PRIMARY KEY,
    VehiculoID INT,
    ClienteID INT,
    Fecha_Venta DATE,
    Precio_Venta DECIMAL(10, 2),
    UsuarioID INT,
    FOREIGN KEY (VehiculoID) REFERENCES Vehiculos(VehiculoID),
    FOREIGN KEY (ClienteID) REFERENCES Clientes(ClienteID),
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);

CREATE PROCEDURE sp_InsertarModelo
    @MarcaID INT,
    @NombreModelo VARCHAR(50)
AS
BEGIN
    INSERT INTO Modelos (MarcaID, Nombre)
    VALUES (@MarcaID, @NombreModelo);
END;

select * from Usuarios

INSERT INTO Usuarios
VALUES (1,'Elias Rivera', '123456', 'Vendedor',25/11/2024);

INSERT INTO Vehiculos (MarcaID, ModeloID, Año, Existencias, Transmision, Precio, Color, Caracteristicas_Adicionales, ProveedorID)
VALUES (1, 1, 2022, 5, 'Automática', 25000.00, 'Rojo', 'Asientos de cuero, Bluetooth', 1);

INSERT INTO VehiculosProveedores (VehiculoID, ProveedorID)
VALUES (1, 1);

INSERT INTO Marcas (Nombre)
VALUES ('Toyota');

INSERT INTO Modelos (MarcaID, Nombre)
VALUES (1, 'Corolla');

INSERT INTO Mantenimientos (MantenimientoID, VehiculoID, Fecha_Mantenimiento, Descripcion, UsuarioID)
VALUES (1, 1, '2024-11-01', 'Cambio de aceite', 1);

INSERT INTO Proveedores (Nombre, Contacto)
VALUES ('AutoPartes SA', 'autopartes@example.com');

INSERT INTO Clientes (ClienteID, Nombre, Apellido, Email, Telefono)
VALUES (1, 'Juan', 'Pérez', 'juan.perez@example.com', '123456789');

INSERT INTO Ventas (VentaID, VehiculoID, ClienteID, Fecha_Venta, Precio_Venta, UsuarioID)
VALUES (1, 1, 1, '2024-11-10', 24000.00, 1);

-- Insertar 20 registros en la tabla Marcas
INSERT INTO Marcas (Nombre)
VALUES 
('Toyota'), 
('Ford'), 
('Chevrolet'), 
('Honda'), 
('BMW'), 
('Mercedes-Benz'), 
('Nissan'), 
('Volkswagen'), 
('Hyundai'), 
('Kia'), 
('Mazda'), 
('Subaru'), 
('Tesla'), 
('Lexus'), 
('Jeep'), 
('Audi'), 
('Porsche'), 
('Volvo'), 
('Ferrari'), 
('Lamborghini');


INSERT INTO Modelos (MarcaID, Nombre)
VALUES
(1, 'Corolla'), (1, 'Camry'),
(2, 'F-150'), (2, 'Mustang'),
(3, 'Silverado'), (3, 'Camaro'),
(4, 'Civic'), (4, 'Accord'),
(5, 'X5'), (5, '3 Series'),
(6, 'C-Class'), (6, 'E-Class'),
(7, 'Altima'), (7, 'Sentra'),
(8, 'Golf'), (8, 'Passat'),
(9, 'Elantra'), (9, 'Tucson'),
(10, 'Sportage'), (10, 'Sorento'),
(11, 'CX-5'), (11, 'Mazda3'),
(12, 'Outback'), (12, 'Impreza'),
(13, 'Model S'), (13, 'Model 3'),
(14, 'RX'), (14, 'NX'),
(15, 'Wrangler'), (15, 'Cherokee'),
(16, 'A4'), (16, 'Q5'),
(17, '911'), (17, 'Cayenne'),
(18, 'XC90'), (18, 'XC60'),
(19, '488 GTB'), (19, 'Portofino'),
(20, 'Huracán'), (20, 'Aventador');



select  * from Mantenimientos

select * from Vehiculos

SELECT 
                                    v.VehiculoID, 
                                    ma.Nombre AS Marca,
                                    mo.Nombre AS Modelo,
                                    v.Año,
                                    v.Existencias,
                                    v.Transmision,
                                    v.Precio,
                                    v.Color,
                                    v.Caracteristicas_Adicionales AS Detalles,
                                    p.Nombre AS Proveedor
                                 FROM 
                                    Vehiculos v
                                 INNER JOIN 
                                    Marcas ma ON v.MarcaID = ma.MarcaID
                                 INNER JOIN 
                                    Modelos mo ON v.ModeloID = mo.ModeloID
                                 INNER JOIN 
                                    Proveedores p ON v.ProveedorID = p.ProveedorID

									select * from Proveedores 

									drop database INVENTARIO