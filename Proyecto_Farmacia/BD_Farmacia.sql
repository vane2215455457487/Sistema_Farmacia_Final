create database SistemaFarmacia
go

use SistemaFarmacia
go

DROP TABLE Producto;
GO

CREATE TABLE Producto(
    codigo int identity(1,1) primary key,
    nombre varchar(100) not null,
    categoria varchar(50) not null,
    preciocompra decimal(10,2) not null,
    precioventa decimal(10,2) not null,
    stock int not null,
    fechavencimiento datetime not null
);
GO


INSERT INTO Producto (nombre, categoria, preciocompra, precioventa, stock, fechavencimiento)
VALUES ('Ibuprofeno 400mg', 'Tabletas', 3.00, 5.50, 80, '2027-01-15')
INSERT INTO Producto (nombre, categoria, preciocompra, precioventa, stock, fechavencimiento)
VALUES ('Paracetamol 500mg', 'Analgesicos', 0.30, 0.25, 120, '2025-08-15')
INSERT INTO Producto (nombre, categoria, preciocompra, precioventa, stock, fechavencimiento)
VALUES ('Amoxicilina 500mg', 'Antibioticos', 0.30, 0.75, 60, '2025-09-10')
INSERT INTO Producto (nombre, categoria, preciocompra, precioventa, stock, fechavencimiento)
VALUES ('Loratadina 10mg', 'Antihistaminicos', 0.15, 0.40, 45, '2025-11-05')
INSERT INTO Producto (nombre, categoria, preciocompra, precioventa, stock, fechavencimiento)
VALUES ('Vitamina c 500mg', 'Vitaminas', 0.18, 0.45, 30, '2025-12-12');
GO


create table Usuarios(
    usuario varchar (100) not null primary key,
    clave varchar (100) not null,
    cargo varchar (50) not null
    )
go

select * from Usuarios

insert into Usuarios(usuario, clave, cargo)
values ('admin',123,'Administrador'), 
('cajero',456,'Cajero'),
('almacen',789,'Almacenero');
go



create procedure sp_listar_producto
as
select * from producto order by codigo
go


CREATE PROCEDURE sp_login
(
    @usuario VARCHAR(50),
    @clave VARCHAR(50)
)
AS
BEGIN

    SELECT cargo
    FROM Usuarios
    WHERE usuario = @usuario
    AND clave = @clave

END
GO

create procedure sp_buscar_producto
@codigo int
as
select codigo,nombre,categoria,preciocompra,precioventa,fechavencimiento from producto where codigo like @codigo + '%'
go

-- PA para registrar producto

CREATE PROCEDURE sp_insertar_producto
(
    @nombre VARCHAR(100),
    @categoria VARCHAR(50),
    @preciocompra DECIMAL(10,2),
    @precioventa DECIMAL(10,2),
    @stock INT,
    @fechavencimiento DATE
)
AS
BEGIN

    INSERT INTO Producto
    (
        Nombre,
        Categoria,
        PrecioCompra,
        PrecioVenta,
        Stock,
        FechaVencimiento
    )
    VALUES
    (
        @nombre,
        @categoria,
        @preciocompra,
        @precioventa,
        @stock,
        @fechavencimiento
    )

END
GO

-- pa para eliminar producto
CREATE PROCEDURE sp_eliminar_producto
(
    @codigo INT
)
AS
BEGIN

    DELETE FROM Producto
    WHERE Codigo = @codigo

END
GO


--PA para modificar productos
CREATE PROCEDURE sp_editar_producto
(
    @codigo INT,
    @nombre VARCHAR(100),
    @categoria VARCHAR(50),
    @preciocompra DECIMAL(10,2),
    @precioventa DECIMAL(10,2),
    @stock INT,
    @fechavencimiento DATE
)
AS
BEGIN

    UPDATE Producto
    SET

        Nombre = @nombre,
        Categoria = @categoria,
        PrecioCompra = @preciocompra,
        PrecioVenta = @precioventa,
        Stock = @stock,
        FechaVencimiento = @fechavencimiento

    WHERE Codigo = @codigo

END
GO

--pa para buscar
CREATE PROCEDURE sp_buscar_producto_x_nombre
(
    @nombre VARCHAR(100)
)
AS
BEGIN

    SELECT *
    FROM Producto
    WHERE Nombre LIKE '%' + @nombre + '%'

END
GO


--PA Para mostar los productos a vencer
CREATE PROCEDURE sp_productos_vencer
AS
BEGIN

    SELECT *
    FROM Producto
    WHERE FechaVencimiento <= DATEADD(DAY,30,GETDATE())

END
GO

