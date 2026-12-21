IF DB_ID(N'MinisuperDB') IS NULL
BEGIN
	CREATE DATABASE MinisuperDB;
END;
GO

USE MinisuperDB;
GO

IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Categoria
	(
		IDCategoria INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categoria PRIMARY KEY,
		NombreCategoria NVARCHAR(100) NOT NULL,
		Estado BIT NOT NULL CONSTRAINT DF_Categoria_Estado DEFAULT (1),
		CONSTRAINT UQ_Categoria_Nombre UNIQUE (NombreCategoria)
	);
END;
GO

IF OBJECT_ID(N'dbo.Producto', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Producto
	(
		IDProducto INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Producto PRIMARY KEY,
		NombreProducto NVARCHAR(150) NOT NULL,
		IDCategoria INT NOT NULL,
		PrecioCosto DECIMAL(18,2) NOT NULL,
		PrecioVenta DECIMAL(18,2) NOT NULL,
		StockActual INT NOT NULL CONSTRAINT DF_Producto_StockActual DEFAULT (0),
		StockMinimo INT NOT NULL CONSTRAINT DF_Producto_StockMinimo DEFAULT (0),
		AplicaIva BIT NOT NULL CONSTRAINT DF_Producto_AplicaIva DEFAULT (0),
		Estado BIT NOT NULL CONSTRAINT DF_Producto_Estado DEFAULT (1),
		ImagenUrl NVARCHAR(300) NULL,
		CONSTRAINT FK_Producto_Categoria FOREIGN KEY (IDCategoria) REFERENCES dbo.Categoria(IDCategoria),
		CONSTRAINT CK_Producto_Precios CHECK (PrecioCosto >= 0 AND PrecioVenta >= 0),
		CONSTRAINT CK_Producto_Existencias CHECK (StockActual >= 0 AND StockMinimo >= 0)
	);
END;
GO

-- Migracion idempotente: si dbo.Producto ya existia con StockActual/StockMinimo DECIMAL, convertirlos a INT
IF EXISTS (
	SELECT 1
	FROM sys.columns c
	INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
	WHERE c.object_id = OBJECT_ID(N'dbo.Producto')
	  AND c.name IN (N'StockActual', N'StockMinimo')
	  AND t.name <> N'int'
)
BEGIN
	DECLARE @sqlDropProd NVARCHAR(MAX) = N'';

	SELECT @sqlDropProd = @sqlDropProd + N'ALTER TABLE dbo.Producto DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';'
	FROM sys.default_constraints dc
	INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
	WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Producto')
	  AND c.name IN (N'StockActual', N'StockMinimo');

	IF OBJECT_ID(N'dbo.CK_Producto_Existencias', N'C') IS NOT NULL
		SET @sqlDropProd = @sqlDropProd + N'ALTER TABLE dbo.Producto DROP CONSTRAINT CK_Producto_Existencias;';

	IF LEN(@sqlDropProd) > 0
		EXEC sp_executesql @sqlDropProd;

	UPDATE dbo.Producto
	SET StockActual = ROUND(StockActual, 0),
		StockMinimo = ROUND(StockMinimo, 0);

	ALTER TABLE dbo.Producto ALTER COLUMN StockActual INT NOT NULL;
	ALTER TABLE dbo.Producto ALTER COLUMN StockMinimo INT NOT NULL;

	ALTER TABLE dbo.Producto ADD CONSTRAINT DF_Producto_StockActual DEFAULT (0) FOR StockActual;
	ALTER TABLE dbo.Producto ADD CONSTRAINT DF_Producto_StockMinimo DEFAULT (0) FOR StockMinimo;
	ALTER TABLE dbo.Producto ADD CONSTRAINT CK_Producto_Existencias CHECK (StockActual >= 0 AND StockMinimo >= 0);
END;
GO

-- Migracion idempotente: agregar columna ImagenUrl a dbo.Producto si aun no existe
IF COL_LENGTH(N'dbo.Producto', N'ImagenUrl') IS NULL
BEGIN
	ALTER TABLE dbo.Producto ADD ImagenUrl NVARCHAR(300) NULL;
END;
GO

IF OBJECT_ID(N'dbo.Cliente', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Cliente
	(
		IDCliente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY,
		Identificacion NVARCHAR(20) NOT NULL,
		TipoIdentificacion NVARCHAR(30) NOT NULL,
		NombreCliente NVARCHAR(100) NOT NULL,
		ApellidoCliente NVARCHAR(100) NOT NULL,
		Direccion NVARCHAR(250) NOT NULL CONSTRAINT DF_Cliente_Direccion DEFAULT (N''),
		Telefono NVARCHAR(30) NOT NULL CONSTRAINT DF_Cliente_Telefono DEFAULT (N''),
		CONSTRAINT UQ_Cliente_Identificacion UNIQUE (Identificacion)
	);
END;
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Usuario
	(
		IDUsuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
		NombreUsuario NVARCHAR(150) NOT NULL,
		Cedula NVARCHAR(20) NOT NULL,
		Username NVARCHAR(50) NOT NULL,
		Contrasena NVARCHAR(256) NOT NULL,
		Rol NVARCHAR(30) NOT NULL,
		Estado BIT NOT NULL CONSTRAINT DF_Usuario_Estado DEFAULT (1),
		CONSTRAINT UQ_Usuario_Cedula UNIQUE (Cedula),
		CONSTRAINT UQ_Usuario_Username UNIQUE (Username)
	);
END;
GO

IF OBJECT_ID(N'dbo.Factura', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Factura
	(
		IDFactura INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Factura PRIMARY KEY,
		NumeroFactura NVARCHAR(30) NOT NULL,
		FechaFactura DATETIME NOT NULL CONSTRAINT DF_Factura_Fecha DEFAULT (GETDATE()),
		IdCliente INT NOT NULL,
		IdUsuario INT NOT NULL,
		Subtotal0 DECIMAL(18,2) NOT NULL CONSTRAINT DF_Factura_Subtotal0 DEFAULT (0),
		Subtotal15 DECIMAL(18,2) NOT NULL CONSTRAINT DF_Factura_Subtotal15 DEFAULT (0),
		Descuento DECIMAL(18,2) NOT NULL CONSTRAINT DF_Factura_Descuento DEFAULT (0),
		TotalIva DECIMAL(18,2) NOT NULL CONSTRAINT DF_Factura_TotalIva DEFAULT (0),
		TotalPagar DECIMAL(18,2) NOT NULL,
		CONSTRAINT UQ_Factura_Numero UNIQUE (NumeroFactura),
		CONSTRAINT FK_Factura_Cliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IDCliente),
		CONSTRAINT FK_Factura_Usuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IDUsuario),
		CONSTRAINT CK_Factura_Importes CHECK (Subtotal0 >= 0 AND Subtotal15 >= 0 AND Descuento >= 0 AND TotalIva >= 0 AND TotalPagar >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.DetalleFactura', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.DetalleFactura
	(
		IDDetalleFactura INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DetalleFactura PRIMARY KEY,
		IDFactura INT NOT NULL,
		IDProducto INT NOT NULL,
		Descripcion NVARCHAR(150) NOT NULL,
		Cantidad INT NOT NULL,
		PrecioUnitario DECIMAL(18,2) NOT NULL,
		AplicaIva BIT NOT NULL,
		CONSTRAINT FK_DetalleFactura_Factura FOREIGN KEY (IDFactura) REFERENCES dbo.Factura(IDFactura),
		CONSTRAINT FK_DetalleFactura_Producto FOREIGN KEY (IDProducto) REFERENCES dbo.Producto(IDProducto),
		CONSTRAINT CK_DetalleFactura_Cantidad CHECK (Cantidad > 0),
		CONSTRAINT CK_DetalleFactura_Precio CHECK (PrecioUnitario >= 0)
	);
END;
GO

-- Migracion idempotente: si dbo.DetalleFactura ya existia con Cantidad DECIMAL, convertirla a INT
IF EXISTS (
	SELECT 1
	FROM sys.columns c
	INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
	WHERE c.object_id = OBJECT_ID(N'dbo.DetalleFactura')
	  AND c.name = N'Cantidad'
	  AND t.name <> N'int'
)
BEGIN
	IF OBJECT_ID(N'dbo.CK_DetalleFactura_Cantidad', N'C') IS NOT NULL
		ALTER TABLE dbo.DetalleFactura DROP CONSTRAINT CK_DetalleFactura_Cantidad;

	UPDATE dbo.DetalleFactura
	SET Cantidad = CASE WHEN ROUND(Cantidad, 0) < 1 THEN 1 ELSE ROUND(Cantidad, 0) END;

	ALTER TABLE dbo.DetalleFactura ALTER COLUMN Cantidad INT NOT NULL;
	ALTER TABLE dbo.DetalleFactura ADD CONSTRAINT CK_DetalleFactura_Cantidad CHECK (Cantidad > 0);
END;
GO

IF OBJECT_ID(N'dbo.ControlFactura', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.ControlFactura
	(
		Codigo TINYINT NOT NULL CONSTRAINT PK_ControlFactura PRIMARY KEY,
		UltimoNumero BIGINT NOT NULL,
		CONSTRAINT CK_ControlFactura_Codigo CHECK (Codigo = 1),
		CONSTRAINT CK_ControlFactura_UltimoNumero CHECK (UltimoNumero >= 0)
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ControlFactura WHERE Codigo = 1)
BEGIN
	INSERT INTO dbo.ControlFactura (Codigo, UltimoNumero) VALUES (1, 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE NombreCategoria = N'Bebidas')
	INSERT INTO dbo.Categoria (NombreCategoria, Estado) VALUES (N'Bebidas', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE NombreCategoria = N'Abarrotes')
	INSERT INTO dbo.Categoria (NombreCategoria, Estado) VALUES (N'Abarrotes', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE NombreCategoria = N'Limpieza')
	INSERT INTO dbo.Categoria (NombreCategoria, Estado) VALUES (N'Limpieza', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Identificacion = N'9999999999999')
BEGIN
	INSERT INTO dbo.Cliente (Identificacion, TipoIdentificacion, NombreCliente, ApellidoCliente, Direccion, Telefono)
	VALUES (N'9999999999999', N'Consumidor final', N'Consumidor', N'Final', N'', N'');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Username = N'admin')
BEGIN
	INSERT INTO dbo.Usuario (NombreUsuario, Cedula, Username, Contrasena, Rol, Estado)
	VALUES (N'Administrador', N'0000000000', N'admin', N'admin123', N'Administrador', 1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Producto WHERE NombreProducto = N'Agua embotellada')
BEGIN
	INSERT INTO dbo.Producto (NombreProducto, IDCategoria, PrecioCosto, PrecioVenta, StockActual, StockMinimo, AplicaIva, Estado)
	SELECT N'Agua embotellada', IDCategoria, 0.35, 0.50, 100, 10, 0, 1
	FROM dbo.Categoria WHERE NombreCategoria = N'Bebidas';
END;
IF NOT EXISTS (SELECT 1 FROM dbo.Producto WHERE NombreProducto = N'Arroz 1 kg')
BEGIN
	INSERT INTO dbo.Producto (NombreProducto, IDCategoria, PrecioCosto, PrecioVenta, StockActual, StockMinimo, AplicaIva, Estado)
	SELECT N'Arroz 1 kg', IDCategoria, 1.00, 1.25, 50, 8, 0, 1
	FROM dbo.Categoria WHERE NombreCategoria = N'Abarrotes';
END;
IF NOT EXISTS (SELECT 1 FROM dbo.Producto WHERE NombreProducto = N'Detergente')
BEGIN
	INSERT INTO dbo.Producto (NombreProducto, IDCategoria, PrecioCosto, PrecioVenta, StockActual, StockMinimo, AplicaIva, Estado)
	SELECT N'Detergente', IDCategoria, 2.50, 3.25, 30, 5, 1, 1
	FROM dbo.Categoria WHERE NombreCategoria = N'Limpieza';
END;
GO


-- =========================================================
-- PROCEDIMIENTOS ALMACENADOS (dbo.SP_*)

-- =========================================================

-- =========================================================
-- CATEGORIAS
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_ListarCategoriaFiltro
    @Filtro NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDCategoria, NombreCategoria, Estado
    FROM dbo.Categoria
    WHERE Estado = 1
      AND (@Filtro IS NULL OR @Filtro = N'' OR NombreCategoria LIKE N'%' + @Filtro + N'%')
    ORDER BY NombreCategoria;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_InsertarCategoria
    @NombreCategoria NVARCHAR(100),
    @Estado          BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Categoria (NombreCategoria, Estado)
    VALUES (@NombreCategoria, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDCategoria;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ModificarCategoria
    @IDCategoria     INT,
    @NombreCategoria NVARCHAR(100),
    @Estado          BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Categoria
    SET NombreCategoria = @NombreCategoria,
        Estado = @Estado
    WHERE IDCategoria = @IDCategoria;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_EliminarCategoria
    @IDCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Categoria
    SET Estado = 0
    WHERE IDCategoria = @IDCategoria;
END
GO

-- =========================================================
-- PRODUCTOS
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_ListarProductoFiltro
    @Filtro      NVARCHAR(150) = NULL,
    @IDCategoria INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.IDProducto,
           p.NombreProducto,
           p.IDCategoria,
           c.NombreCategoria,
           p.PrecioCosto,
           p.PrecioVenta,
           p.StockActual,
           p.StockMinimo,
           p.AplicaIva,
           p.Estado,
           p.ImagenUrl
    FROM dbo.Producto p
    INNER JOIN dbo.Categoria c ON p.IDCategoria = c.IDCategoria
    WHERE p.Estado = 1
      AND (@IDCategoria IS NULL OR @IDCategoria = 0 OR p.IDCategoria = @IDCategoria)
      AND (@Filtro IS NULL OR @Filtro = N'' OR p.NombreProducto LIKE N'%' + @Filtro + N'%')
    ORDER BY p.NombreProducto;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ObtenerProductoPorId
    @IDProducto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.IDProducto,
           p.NombreProducto,
           p.IDCategoria,
           c.NombreCategoria,
           p.PrecioCosto,
           p.PrecioVenta,
           p.StockActual,
           p.StockMinimo,
           p.AplicaIva,
           p.Estado,
           p.ImagenUrl
    FROM dbo.Producto p
    INNER JOIN dbo.Categoria c ON p.IDCategoria = c.IDCategoria
    WHERE p.IDProducto = @IDProducto AND p.Estado = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_InsertarProducto
    @NombreProducto NVARCHAR(150),
    @IDCategoria    INT,
    @PrecioCosto    DECIMAL(18,2),
    @PrecioVenta    DECIMAL(18,2),
    @StockActual    INT,
    @StockMinimo    INT,
    @AplicaIva      BIT,
    @Estado         BIT = 1,
    @ImagenUrl      NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Producto
        (NombreProducto, IDCategoria, PrecioCosto, PrecioVenta, StockActual, StockMinimo, AplicaIva, Estado, ImagenUrl)
    VALUES
        (@NombreProducto, @IDCategoria, @PrecioCosto, @PrecioVenta, @StockActual, @StockMinimo, @AplicaIva, @Estado, @ImagenUrl);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDProducto;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ModificarProducto
    @IDProducto     INT,
    @NombreProducto NVARCHAR(150),
    @IDCategoria    INT,
    @PrecioCosto    DECIMAL(18,2),
    @PrecioVenta    DECIMAL(18,2),
    @StockActual    INT,
    @StockMinimo    INT,
    @AplicaIva      BIT,
    @Estado         BIT,
    @ImagenUrl      NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Producto
    SET NombreProducto = @NombreProducto,
        IDCategoria = @IDCategoria,
        PrecioCosto = @PrecioCosto,
        PrecioVenta = @PrecioVenta,
        StockActual = @StockActual,
        StockMinimo = @StockMinimo,
        AplicaIva = @AplicaIva,
        Estado = @Estado,
        ImagenUrl = @ImagenUrl
    WHERE IDProducto = @IDProducto;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_EliminarProducto
    @IDProducto INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Producto
    SET Estado = 0
    WHERE IDProducto = @IDProducto;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DescontarStockProducto
    @IDProducto INT,
    @Cantidad   INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StockDisponible INT;

    SELECT @StockDisponible = StockActual
    FROM dbo.Producto WITH (UPDLOCK, ROWLOCK)
    WHERE IDProducto = @IDProducto AND Estado = 1;

    IF @StockDisponible IS NULL
    BEGIN
        RAISERROR(N'No existe un producto activo con ID %d.', 16, 1, @IDProducto);
        RETURN;
    END

    IF @StockDisponible < @Cantidad
    BEGIN
        RAISERROR(N'Existencias insuficientes para el producto con ID %d.', 16, 1, @IDProducto);
        RETURN;
    END

    UPDATE dbo.Producto
    SET StockActual = StockActual - @Cantidad
    WHERE IDProducto = @IDProducto AND Estado = 1 AND StockActual >= @Cantidad;
END
GO

-- =========================================================
-- CLIENTES
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_ListarClienteFiltro
    @Filtro NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDCliente, Identificacion, TipoIdentificacion, NombreCliente,
           ApellidoCliente, Direccion, Telefono
    FROM dbo.Cliente
    WHERE @Filtro IS NULL OR @Filtro = N''
       OR Identificacion LIKE N'%' + @Filtro + N'%'
       OR NombreCliente LIKE N'%' + @Filtro + N'%'
       OR ApellidoCliente LIKE N'%' + @Filtro + N'%'
    ORDER BY ApellidoCliente, NombreCliente;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_BuscarClientePorIdentificacion
    @Identificacion NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDCliente, Identificacion, TipoIdentificacion, NombreCliente,
           ApellidoCliente, Direccion, Telefono
    FROM dbo.Cliente
    WHERE Identificacion = @Identificacion;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_InsertarCliente
    @Identificacion     NVARCHAR(20),
    @TipoIdentificacion NVARCHAR(30),
    @NombreCliente      NVARCHAR(100),
    @ApellidoCliente    NVARCHAR(100),
    @Direccion          NVARCHAR(250) = N'',
    @Telefono           NVARCHAR(30)  = N''
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Cliente
        (Identificacion, TipoIdentificacion, NombreCliente, ApellidoCliente, Direccion, Telefono)
    VALUES
        (@Identificacion, @TipoIdentificacion, @NombreCliente, @ApellidoCliente, ISNULL(@Direccion, N''), ISNULL(@Telefono, N''));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDCliente;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ModificarCliente
    @IDCliente          INT,
    @Identificacion     NVARCHAR(20),
    @TipoIdentificacion NVARCHAR(30),
    @NombreCliente      NVARCHAR(100),
    @ApellidoCliente    NVARCHAR(100),
    @Direccion          NVARCHAR(250) = N'',
    @Telefono           NVARCHAR(30)  = N''
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Cliente
    SET Identificacion = @Identificacion,
        TipoIdentificacion = @TipoIdentificacion,
        NombreCliente = @NombreCliente,
        ApellidoCliente = @ApellidoCliente,
        Direccion = ISNULL(@Direccion, N''),
        Telefono = ISNULL(@Telefono, N'')
    WHERE IDCliente = @IDCliente;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_EliminarCliente
    @IDCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Cliente
    WHERE IDCliente = @IDCliente;
END
GO

-- =========================================================
-- USUARIOS
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_ValidarLogin
    @Username   NVARCHAR(50),
    @Contrasena NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDUsuario, NombreUsuario, Cedula, Username, Contrasena, Rol, Estado
    FROM dbo.Usuario
    WHERE Username = @Username
      AND Contrasena = @Contrasena
      AND Estado = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ListarUsuarioFiltro
    @Filtro NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDUsuario, NombreUsuario, Cedula, Username, Rol, Estado
    FROM dbo.Usuario
    WHERE @Filtro IS NULL OR @Filtro = N''
       OR NombreUsuario LIKE N'%' + @Filtro + N'%'
       OR Cedula LIKE N'%' + @Filtro + N'%'
       OR Username LIKE N'%' + @Filtro + N'%'
       OR Rol LIKE N'%' + @Filtro + N'%'
    ORDER BY NombreUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_InsertarUsuario
    @NombreUsuario NVARCHAR(150),
    @Cedula        NVARCHAR(20),
    @Username      NVARCHAR(50),
    @Contrasena    NVARCHAR(256),
    @Rol           NVARCHAR(30),
    @Estado        BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Usuario (NombreUsuario, Cedula, Username, Contrasena, Rol, Estado)
    VALUES (@NombreUsuario, @Cedula, @Username, @Contrasena, @Rol, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ModificarUsuario
    @IDUsuario     INT,
    @NombreUsuario NVARCHAR(150),
    @Cedula        NVARCHAR(20),
    @Username      NVARCHAR(50),
    @Contrasena    NVARCHAR(256),
    @Rol           NVARCHAR(30),
    @Estado        BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Usuario
    SET NombreUsuario = @NombreUsuario,
        Cedula = @Cedula,
        Username = @Username,
        Contrasena = @Contrasena,
        Rol = @Rol,
        Estado = @Estado
    WHERE IDUsuario = @IDUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_EliminarUsuario
    @IDUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Usuario
    SET Estado = 0
    WHERE IDUsuario = @IDUsuario;
END
GO

-- =========================================================
-- CONTROL FACTURA
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_ObtenerSiguienteNumeroFactura
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Consecutivo TABLE (UltimoNumero BIGINT);

    UPDATE dbo.ControlFactura WITH (ROWLOCK)
    SET UltimoNumero = UltimoNumero + 1
    OUTPUT INSERTED.UltimoNumero INTO @Consecutivo
    WHERE Codigo = 1;

    IF NOT EXISTS (SELECT 1 FROM @Consecutivo)
    BEGIN
        RAISERROR(N'No existe el contador de facturas en dbo.ControlFactura.', 16, 1);
        RETURN;
    END

    SELECT UltimoNumero,
           N'001-001-' + RIGHT(REPLICATE(N'0', 9) + CAST(UltimoNumero AS NVARCHAR(20)), 9) AS NumeroFactura
    FROM @Consecutivo;
END
GO

-- =========================================================
-- FACTURAS (cabecera)
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_InsertarFactura
    @NumeroFactura NVARCHAR(30),
    @FechaFactura  DATETIME,
    @IdCliente     INT,
    @IdUsuario     INT,
    @Subtotal0     DECIMAL(18,2),
    @Subtotal15    DECIMAL(18,2),
    @Descuento     DECIMAL(18,2),
    @TotalIva      DECIMAL(18,2),
    @TotalPagar    DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Factura
        (NumeroFactura, FechaFactura, IdCliente, IdUsuario, Subtotal0, Subtotal15, Descuento, TotalIva, TotalPagar)
    VALUES
        (@NumeroFactura, @FechaFactura, @IdCliente, @IdUsuario, @Subtotal0, @Subtotal15, @Descuento, @TotalIva, @TotalPagar);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDFactura;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ListarFacturaFiltro
    @Filtro NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT f.IDFactura,
           f.NumeroFactura,
           f.FechaFactura,
           f.IdCliente,
           c.Identificacion,
           c.NombreCliente + N' ' + c.ApellidoCliente AS NombreCompletoCliente,
           f.IdUsuario,
           u.NombreUsuario,
           f.Subtotal0,
           f.Subtotal15,
           f.Descuento,
           f.TotalIva,
           f.TotalPagar
    FROM dbo.Factura f
    INNER JOIN dbo.Cliente c ON f.IdCliente = c.IDCliente
    INNER JOIN dbo.Usuario u ON f.IdUsuario = u.IDUsuario
    WHERE @Filtro IS NULL OR @Filtro = N''
       OR f.NumeroFactura LIKE N'%' + @Filtro + N'%'
       OR c.Identificacion LIKE N'%' + @Filtro + N'%'
       OR c.NombreCliente LIKE N'%' + @Filtro + N'%'
       OR c.ApellidoCliente LIKE N'%' + @Filtro + N'%'
    ORDER BY f.FechaFactura DESC, f.IDFactura DESC;
END
GO

-- =========================================================
-- DETALLE FACTURA
-- =========================================================
CREATE OR ALTER PROCEDURE dbo.SP_InsertarDetalleFactura
    @IDFactura      INT,
    @IDProducto     INT,
    @Descripcion    NVARCHAR(150),
    @Cantidad       INT,
    @PrecioUnitario DECIMAL(18,2),
    @AplicaIva      BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DetalleFactura
        (IDFactura, IDProducto, Descripcion, Cantidad, PrecioUnitario, AplicaIva)
    VALUES
        (@IDFactura, @IDProducto, @Descripcion, @Cantidad, @PrecioUnitario, @AplicaIva);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IDDetalleFactura;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_ListarDetallePorFactura
    @IDFactura INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDDetalleFactura,
           IDFactura,
           IDProducto,
           Descripcion,
           Cantidad,
           PrecioUnitario,
           AplicaIva
    FROM dbo.DetalleFactura
    WHERE IDFactura = @IDFactura
    ORDER BY IDDetalleFactura;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_EliminarFactura
    @IDFactura INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TransaccionLocal BIT = 0;

    IF @@TRANCOUNT = 0
    BEGIN
        BEGIN TRANSACTION;
        SET @TransaccionLocal = 1;
    END

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Factura WHERE IDFactura = @IDFactura)
        BEGIN
            RAISERROR(N'No existe la factura con ID %d.', 16, 1, @IDFactura);
            RETURN;
        END

        -- Devolver el stock de cada producto incluido en la factura
        UPDATE p
        SET p.StockActual = p.StockActual + d.CantidadDevuelta
        FROM dbo.Producto p
        INNER JOIN (
            SELECT IDProducto, SUM(Cantidad) AS CantidadDevuelta
            FROM dbo.DetalleFactura
            WHERE IDFactura = @IDFactura
            GROUP BY IDProducto
        ) d ON p.IDProducto = d.IDProducto;

        -- Eliminar detalles y cabecera de la factura
        DELETE FROM dbo.DetalleFactura
        WHERE IDFactura = @IDFactura;

        DELETE FROM dbo.Factura
        WHERE IDFactura = @IDFactura;

        IF @TransaccionLocal = 1
            COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @TransaccionLocal = 1 AND @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO
