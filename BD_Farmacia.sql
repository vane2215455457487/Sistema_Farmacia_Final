create database BD_Farmacia
go

use BD_Farmacia
go


CREATE TABLE Productos( 
    IdProducto INT PRIMARY KEY IDENTITY(1,1), 
    Nombre VARCHAR(100) NOT NULL, 
    Categoria VARCHAR(100) NOT NULL, 
    PrecioCompra DECIMAL(10,2) NOT NULL, 
    PrecioVenta DECIMAL(10,2) NOT NULL, 
    Stock INT NOT NULL, 
    FechaVencimiento DATE NOT NULL 
   ) 


CREATE TABLE Usuarios(
    IdUsuario INT PRIMARY KEY IDENTITY,
    Usuario VARCHAR(50),
    Clave VARCHAR(50),
    Rol VARCHAR(20)
)


CREATE TABLE Clientes(
    IdCliente INT PRIMARY KEY IDENTITY,
    DNI VARCHAR(8),
    Nombre VARCHAR(100),
    Apellido VARCHAR(100)
)


CREATE TABLE Ventas(
    IdVenta INT PRIMARY KEY IDENTITY,
    IdCliente INT,
    Fecha DATETIME,
    Total DECIMAL(10,2)
)


CREATE TABLE DetalleVenta( 
    IdDetalle INT PRIMARY KEY IDENTITY(1,1), 
    IdVenta INT NOT NULL, IdProducto INT NOT NULL, 
    Cantidad INT NOT NULL, 
    Precio DECIMAL(10,2) NOT NULL, 
    SubTotal DECIMAL(10,2) NOT NULL, 
    CONSTRAINT FK_DetalleVenta_Ventas FOREIGN KEY(IdVenta) 
    REFERENCES Ventas(IdVenta), 
    CONSTRAINT FK_DetalleVenta_Productos FOREIGN KEY(IdProducto) 
    REFERENCES Productos(IdProducto) 
) 
GO



INSERT INTO Usuarios(Usuario, Clave, Rol) 
    VALUES 
    ('admin', '123', 'ADMIN'), 
    ('caja', '456', 'CAJA'), 
    ('almacen', '789', 'ALMACEN') 
GO


INSERT INTO Productos (Nombre, Categoria, PrecioCompra, PrecioVenta, Stock, FechaVencimiento) 
VALUES 
    ('Paracetamol', 'Medicamentos', 1.50, 3.00, 50, '2026-12-20'), 
    ('Ibuprofeno', 'Medicamentos', 2.00, 4.50, 8, '2026-06-15'), 
    ('Amoxicilina', 'Antibioticos', 5.00, 9.00, 15, '2026-06-05'), 
    ('Alcohol 70%', 'Higiene', 3.50, 6.00, 5, '2027-01-10') 
GO


CREATE PROCEDURE SP_LOGIN ( 
    @Usuario VARCHAR(50), 
    @Clave VARCHAR(50) ) 
    AS 
    BEGIN SELECT * FROM Usuarios 
    WHERE Usuario = @Usuario AND Clave = @Clave 
END 
GO


CREATE PROCEDURE SP_LISTAR_PRODUCTOS 
AS 
BEGIN SELECT Nombre, Categoria, PrecioCompra, PrecioVenta, Stock, FechaVencimiento FROM Productos
END 
GO 

CREATE PROCEDURE SP_INSERTAR_PRODUCTO ( 
@Nombre VARCHAR(100), 
@Categoria VARCHAR(100), 
@PrecioCompra DECIMAL(10,2), 
@PrecioVenta DECIMAL(10,2), 
@Stock INT, 
@FechaVencimiento DATE 
) 
AS 
BEGIN 
INSERT INTO Productos ( Nombre, Categoria, PrecioCompra, PrecioVenta, Stock, FechaVencimiento ) 
VALUES ( @Nombre, @Categoria, @PrecioCompra, @PrecioVenta, @Stock, @FechaVencimiento ) 
END 
GO 


CREATE PROCEDURE SP_EDITAR_PRODUCTO ( 
@IdProducto INT, 
@Nombre VARCHAR(100), 
@Categoria VARCHAR(100), 
@PrecioCompra DECIMAL(10,2), 
@PrecioVenta DECIMAL(10,2), 
@Stock INT, 
@FechaVencimiento DATE 
) 
AS 
BEGIN UPDATE Productos 
SET 
Nombre = @Nombre, 
Categoria = @Categoria, 
PrecioCompra = @PrecioCompra, 
PrecioVenta = @PrecioVenta, 
Stock = @Stock, 
FechaVencimiento = @FechaVencimiento 
WHERE IdProducto = @IdProducto 
END 
GO 



CREATE PROCEDURE SP_ELIMINAR_PRODUCTO ( 
@IdProducto INT 
) 
AS 
BEGIN 
DELETE FROM Productos 
WHERE IdProducto = @IdProducto 
END 
GO


CREATE PROCEDURE SP_PRODUCTOS_POR_VENCER 
AS 
BEGIN 
SELECT * FROM Productos 
WHERE FechaVencimiento <= DATEADD(DAY,30,GETDATE()
) 
END 
GO 



CREATE PROCEDURE SP_PRODUCTOS_STOCK_BAJO 
AS 
BEGIN 
SELECT * FROM Productos 
WHERE Stock < 10 
END 
GO


create procedure SP_BUSCAR_PRODUCTO
@Nombre varchar(100)
as
select Nombre,Categoria,Preciocompra,Precioventa,FechaVencimiento, Stock 
from productos 
where Nombre like '%' + @Nombre + '%'
go

CREATE PROCEDURE SP_LISTAR_CLIENTES
AS
BEGIN
    SELECT *
    FROM Clientes
END
GO



CREATE PROCEDURE SP_BUSCAR_CLIENTE_DNI
(
    @DNI VARCHAR(8)
)
AS
BEGIN
    SELECT *
    FROM Clientes
    WHERE DNI = @DNI
END
GO


CREATE PROCEDURE SP_INSERTAR_CLIENTE
(
    @DNI VARCHAR(8),
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100)
)
AS
BEGIN
    INSERT INTO Clientes
    (
        DNI,
        Nombre,
        Apellido
    )
    VALUES
    (
        @DNI,
        @Nombre,
        @Apellido
    )
END
GO


INSERT INTO Clientes (DNI, Nombre, Apellido)
VALUES  ('12345678','Juan','Perez'),
        ('87654321','Maria','Gomez'),
        ('11112222','Luis','Torres')



CREATE PROCEDURE SP_INSERTAR_CLIENTE_RETORNAR_ID
(
    @DNI VARCHAR(8),
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100)
)
AS
BEGIN
    INSERT INTO Clientes(DNI, Nombre, Apellido)
    VALUES(@DNI, @Nombre, @Apellido)

    SELECT SCOPE_IDENTITY()
END
GO


CREATE PROCEDURE SP_INSERTAR_VENTA
(
    @IdCliente INT,
    @Total DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO Ventas(IdCliente, Fecha, Total)
    VALUES(@IdCliente, GETDATE(), @Total)

    SELECT SCOPE_IDENTITY()
END
GO



CREATE PROCEDURE SP_INSERTAR_DETALLE_VENTA
(
    @IdVenta INT,
    @IdProducto INT,
    @Cantidad INT,
    @Precio DECIMAL(10,2),
    @SubTotal DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO DetalleVenta
    (
        IdVenta,
        IdProducto,
        Cantidad,
        Precio,
        SubTotal
    )
    VALUES
    (
        @IdVenta,
        @IdProducto,
        @Cantidad,
        @Precio,
        @SubTotal
    )

    UPDATE Productos
    SET Stock = Stock - @Cantidad
    WHERE IdProducto = @IdProducto
END
GO


SELECT * FROM Ventas
ORDER BY IdVenta DESC

SELECT * FROM DetalleVenta
ORDER BY IdDetalle DESC
