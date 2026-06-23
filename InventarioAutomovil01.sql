/*Como empresa nos hemos visto en la obligacion de solicitarnos una base de datos para nuestro proyecto de
Inventario de autos.Como grupo de trabajo hemos decidido obtener diferentes tipos de ideas sobre esta base
de datos y presentarla de la siguente manera.*/
CREATE DATABASE InventarioAutomovil01;

Use InventarioAutomovil01;
/* Creación de las tablas */

-- Tabla de Proveedores 
CREATE TABLE Proveedores (
    ID_Proveedor INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100),
    Contacto VARCHAR(100),
    Telefono VARCHAR(15),
    Correo_Electronico VARCHAR(100)
);

/* Tabla de Usuarios */
CREATE TABLE Usuarios (
    ID_Usuario INT PRIMARY KEY IDENTITY(1,1),
    Nombre_Usuario VARCHAR(50),
    Contraseña VARCHAR(50),
    Rol VARCHAR(20)
);

/* Tabla de Vehículos */
CREATE TABLE Vehiculos (
    ID_Vehiculo INT PRIMARY KEY IDENTITY(1,1),
    Marca VARCHAR(50),
    Modelo VARCHAR(50),
    Año INT,
    Estado VARCHAR(20),
    Transmision VARCHAR(20),
    Precio DECIMAL(10, 2),
    Color VARCHAR(30),
    Caracteristicas_Adicionales TEXT,
    ID_Proveedor INT FOREIGN KEY REFERENCES Proveedores(ID_Proveedor),
    ID_Usuario INT FOREIGN KEY REFERENCES Usuarios(ID_Usuario)
);

/* Tabla de Clientes */
CREATE TABLE Clientes (
    ID_Cliente INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(50),
    Apellido VARCHAR(50),
    Telefono VARCHAR(15),
    Correo_Electronico VARCHAR(100)
);

/* Tabla de Ventas */
CREATE TABLE Ventas (
    ID_Venta INT PRIMARY KEY IDENTITY(1,1),
    ID_Vehiculo INT FOREIGN KEY REFERENCES Vehiculos(ID_Vehiculo),
    ID_Cliente INT FOREIGN KEY REFERENCES Clientes(ID_Cliente),
    Fecha_Venta DATE,
    Precio_Venta DECIMAL(10, 2),
    ID_Usuario INT FOREIGN KEY REFERENCES Usuarios(ID_Usuario) -- Nuevo campo para registrar el usuario responsable de la venta
);

/* Tabla de Reservas */
CREATE TABLE Reservas (
    ID_Reserva INT PRIMARY KEY IDENTITY(1,1),
    ID_Vehiculo INT FOREIGN KEY REFERENCES Vehiculos(ID_Vehiculo),
    ID_Cliente INT FOREIGN KEY REFERENCES Clientes(ID_Cliente),
    Fecha_Reserva DATE,
    Estado_Reserva VARCHAR(20),
    ID_Usuario INT FOREIGN KEY REFERENCES Usuarios(ID_Usuario) -- Nuevo campo para registrar el usuario que gestiona la reserva
);

/* Tabla de Mantenimientos */
CREATE TABLE Mantenimientos (
    ID_Mantenimiento INT PRIMARY KEY IDENTITY(1,1),
    ID_Vehiculo INT FOREIGN KEY REFERENCES Vehiculos(ID_Vehiculo),
    Fecha_Mantenimiento DATE,
    Descripcion TEXT,
    Costo DECIMAL(10, 2),
    ID_Usuario INT FOREIGN KEY REFERENCES Usuarios(ID_Usuario) -- Nuevo campo para registrar el usuario responsable del mantenimiento
);

/* Ejemplos para rellenar la base de datos (PRUEBA PILOTO) */

/* Insertar un nuevo proveedor */
INSERT INTO Proveedores (Nombre, Contacto, Telefono, Correo_Electronico)
VALUES ('Proveedor A', 'Carlos López', '0987654321', 'contacto@proveedora.com');

/* Insertar un nuevo usuario */
INSERT INTO Usuarios (Nombre_Usuario, Contraseña, Rol)
VALUES ('adminMiguel', 'password123', 'Administrador');

/* Insertar un nuevo vehículo */
INSERT INTO Vehiculos (Marca, Modelo, Año, Estado, Transmision, Precio, Color, Caracteristicas_Adicionales, ID_Proveedor, ID_Usuario)
VALUES ('Toyota', 'Corolla', 2023, 'Disponible', 'Automática', 25000.00, 'Rojo', 'Aire acondicionado, GPS', 1, 1); /* Asumiendo que el ID_Proveedor 1 y ID_Usuario 1 existen */

/* Consultaremos los registros para nuestras tablas requeridas */

/* Consultar todos los vehículos disponibles */
SELECT * FROM Vehiculos WHERE Estado = 'Disponible';

/* Consultar todos los usuarios */
SELECT * FROM Usuarios;

/* Consultar todos los proveedores */
SELECT * FROM Proveedores;

/* Consultar el historial de ventas */
SELECT * FROM Ventas;


----EJECUTACION 
-- Tabla de Proveedores
INSERT INTO Proveedores (Nombre, Contacto, Telefono, Correo_Electronico)
VALUES 
('Proveedor B', 'Ana Martínez', '0987654322', 'Martínez@proveedorb.com'),
('Proveedor C', 'Luis Herrera', '0987654323', 'Luis@proveedorc.com'),
('Proveedor D', 'María Torres', '0987654324', 'Torres@proveedord.com'),
('Proveedor E', 'Jorge López', '0987654325', 'Jorge@proveedore.com'),
('Proveedor F', 'Beatriz Ramírez', '0987654326', 'Beatriz@proveedorf.com'),
('Proveedor G', 'José Castro', '0987654327', 'Castro@proveedorg.com'),
('Proveedor H', 'Sofía González', '0987654328', 'Sofía@proveedorh.com'),
('Proveedor I', 'Carlos Peralta', '0987654329', 'Carlos@proveedori.com'),
('Proveedor J', 'Elena Moreno', '0987654330', 'Moreno@proveedorj.com'),
('Proveedor K', 'Victor Muñoz', '0987654331', 'Victor@proveedork.com'),
('Proveedor L', 'Laura Pérez', '0987654332', 'Laura@proveedorl.com'),
('Proveedor M', 'Juan Castro', '0987654333', 'Juan@proveedorm.com'),
('Proveedor N', 'Paula Rivera', '0987654334', 'Paula@proveedorn.com'),
('Proveedor O', 'Alberto Vázquez', '0987654335', 'Alberto@proveedoro.com'),
('Proveedor P', 'Lucía Romero', '0987654336', 'Lucía@proveedorp.com');

-- Tabla de Usuarios
INSERT INTO Usuarios (Nombre_Usuario, Contraseña, Rol)
VALUES 
('user1', 'pass1', 'Empleado'),
('user2', 'pass2', 'Empleado'),
('user3', 'pass3', 'Empleado'),
('user4', 'pass4', 'Empleado'),
('user5', 'pass5', 'Empleado'),
('user6', 'pass6', 'Administrador'),
('user7', 'pass7', 'Empleado'),
('user8', 'pass8', 'Empleado'),
('user9', 'pass9', 'Empleado'),
('user10', 'pass10', 'Administrador'),
('user11', 'pass11', 'Empleado'),
('user12', 'pass12', 'Empleado'),
('user13', 'pass13', 'Empleado'),
('user14', 'pass14', 'Empleado'),
('user15', 'pass15', 'Administrador');

-- Tabla de Vehículos
INSERT INTO Vehiculos (Marca, Modelo, Año, Estado, Transmision, Precio, Color, Caracteristicas_Adicionales, ID_Proveedor, ID_Usuario)
VALUES 
('Toyota', 'Camry', 2022, 'Disponible', 'Automática', 28000.00, 'Negro', 'Bluetooth, Cámara trasera', 1, 1),
('Ford', 'Focus', 2021, 'Disponible', 'Manual', 20000.00, 'Azul', 'GPS, Asistente de carril', 2, 2),
('Honda', 'Civic', 2023, 'Vendido', 'Automática', 23000.00, 'Gris', 'Aire acondicionado, Control crucero', 3, 3),
('Chevrolet', 'Malibu', 2021, 'Disponible', 'Automática', 25000.00, 'Blanco', 'GPS, Control de estabilidad', 4, 4),
('Nissan', 'Altima', 2020, 'Reservado', 'Manual', 22000.00, 'Plateado', 'Aire acondicionado, Bluetooth', 5, 5),
('Hyundai', 'Elantra', 2019, 'Disponible', 'Automática', 21000.00, 'Rojo', 'Asistente de frenado, Cámara trasera', 6, 6),
('Kia', 'Optima', 2022, 'Disponible', 'Manual', 24000.00, 'Azul', 'Asistente de carril, Control crucero', 7, 7),
('Volkswagen', 'Jetta', 2021, 'Reservado', 'Automática', 23000.00, 'Blanco', 'Bluetooth, GPS', 8, 8),
('Mazda', '3', 2023, 'Disponible', 'Manual', 26000.00, 'Rojo', 'Control crucero, Cámara trasera', 9, 9),
('Subaru', 'Impreza', 2020, 'Vendido', 'Automática', 27000.00, 'Negro', 'GPS, Bluetooth', 10, 10),
('BMW', 'Serie 3', 2022, 'Disponible', 'Automática', 35000.00, 'Gris', 'Asistente de estacionamiento', 11, 11),
('Audi', 'A4', 2021, 'Disponible', 'Manual', 37000.00, 'Azul', 'Control de tracción, GPS', 12, 12),
('Mercedes', 'C-Class', 2023, 'Disponible', 'Automática', 40000.00, 'Blanco', 'Asistente de estacionamiento', 13, 13),
('Tesla', 'Model 3', 2022, 'Reservado', 'Automática', 45000.00, 'Negro', 'Autopilot, GPS', 14, 14),
('Volvo', 'S60', 2021, 'Disponible', 'Manual', 32000.00, 'Gris', 'Asistente de cambio de carril', 15, 15);

-- Tabla de Clientes
INSERT INTO Clientes (Nombre, Apellido, Telefono, Correo_Electronico)
VALUES 
('Juan', 'Martínez', '1234567890', 'juan@Martínez.com'),
('Ana', 'González', '1234567891', 'ana@González.com'),
('Carlos', 'Pérez', '1234567892', 'carlos@Pérez.com'),
('María', 'López', '1234567893', 'maria@López.com'),
('Luis', 'Torres', '1234567894', 'luis@Torres.com'),
('Beatriz', 'Ramírez', '1234567895', 'beatriz@Ramírez.com'),
('Sofía', 'Hernández', '1234567896', 'sofia@Hernández.com'),
('Fernando', 'Cruz', '1234567897', 'fernando@Cruz.com'),
('Laura', 'Moreno', '1234567898', 'laura@Moreno.com'),
('Pedro', 'Vega', '1234567899', 'pedro@Vega.com'),
('Lucía', 'Soto', '1234567800', 'lucia@Soto.com'),
('Miguel', 'Ortega', '1234567801', 'miguel@Ortega.com'),
('Elena', 'Jiménez', '1234567802', 'elena@Jiménez.com'),
('José', 'García', '1234567803', 'jose@García.com'),
('Paula', 'Núñez', '1234567804', 'paula@Núñez.com');

-- Tabla de Ventas
INSERT INTO Ventas (ID_Vehiculo, ID_Cliente, Fecha_Venta, Precio_Venta, ID_Usuario)
VALUES 
(1, 1, '2023-10-01', 28000.00, 1),
(2, 2, '2023-10-02', 20000.00, 2),
(3, 3, '2023-10-03', 23000.00, 3),
(4, 4, '2023-10-04', 25000.00, 4),
(5, 5, '2023-10-05', 22000.00, 5),
(6, 6, '2023-10-06', 21000.00, 6),
(7, 7, '2023-10-07', 24000.00, 7),
(8, 8, '2023-10-08', 23000.00, 8),
(9, 9, '2023-10-09', 26000.00, 9),
(10, 10, '2023-10-10', 27000.00, 10),
(11, 11, '2023-10-11', 35000.00, 11),
(12, 12, '2023-10-12', 37000.00, 12),
(13, 13, '2023-10-13', 40000.00, 13),
(14, 14, '2023-10-14', 45000.00, 14),
(15, 15, '2023-10-15', 32000.00, 15);

-- Tabla de Reservas
INSERT INTO Reservas (ID_Vehiculo, ID_Cliente, Fecha_Reserva, Estado_Reserva, ID_Usuario)
VALUES 
(1, 2, '2023-10-16', 'Reservado', 1),
(2, 3, '2023-10-17', 'Reservado', 2),
(3, 4, '2023-10-18', 'Reservado', 3),
(4, 5, '2023-10-19', 'Cancelado', 4),
(5, 6, '2023-10-20', 'Reservado', 5),
(6, 7, '2023-10-21', 'Confirmado', 6),
(7, 8, '2023-10-22', 'Reservado', 7),
(8, 9, '2023-10-23', 'Reservado', 8),
(9, 10, '2023-10-24', 'Confirmado', 9),
(10, 11, '2023-10-25', 'Cancelado', 10),
(11, 12, '2023-10-26', 'Reservado', 11),
(12, 13, '2023-10-27', 'Confirmado', 12),
(13, 14, '2023-10-28', 'Reservado', 13),
(14, 15, '2023-10-29', 'Reservado', 14),
(15, 1, '2023-10-30', 'Confirmado', 15);


--Ejecutacion de los registros ya realizado

SELECT * FROM Proveedores;

SELECT * FROM Usuarios;

SELECT * FROM Vehiculos;

SELECT * FROM Clientes;

SELECT * FROM Ventas;

SELECT * FROM Reservas;

SELECT * FROM Mantenimientos;





