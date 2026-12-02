/* Ejecutar en Visual Studio con POSMultiBodega_BD.mdf abierto como conexión de datos. */
IF NOT EXISTS (
    SELECT 1 FROM sys.database_files
    WHERE file_id = 1 AND RIGHT(physical_name, LEN(N'\POSMultiBodega_BD.mdf')) = N'\POSMultiBodega_BD.mdf'
)
    THROW 50001, N'Selecciona el archivo POSMultiBodega_BD.mdf antes de ejecutar el script.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.Roles','U') IS NULL
    CREATE TABLE dbo.Roles
    (
        RolId INT IDENTITY PRIMARY KEY,
        Nombre NVARCHAR(50) NOT NULL UNIQUE
    );
IF OBJECT_ID('dbo.Usuarios','U') IS NULL
    CREATE TABLE dbo.Usuarios
    (
        UsuarioId INT IDENTITY PRIMARY KEY,
        Nombre NVARCHAR(120) NOT NULL,
        Correo NVARCHAR(160) NOT NULL UNIQUE,
        ClaveHash NVARCHAR(512) NOT NULL,
        RolId INT NOT NULL REFERENCES dbo.Roles(RolId),
        Activo BIT NOT NULL DEFAULT 1
    );
IF OBJECT_ID('dbo.Bodegas','U') IS NULL
    CREATE TABLE dbo.Bodegas
    (
        BodegaId INT IDENTITY PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Direccion NVARCHAR(200),
        Telefono NVARCHAR(20),
        Activo BIT NOT NULL DEFAULT 1
    );
IF OBJECT_ID('dbo.Categorias','U') IS NULL
    CREATE TABLE dbo.Categorias
    (
        CategoriaId INT IDENTITY PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL UNIQUE,
        Descripcion NVARCHAR(250),
        Activo BIT NOT NULL DEFAULT 1
    );
IF OBJECT_ID('dbo.Productos','U') IS NULL
    CREATE TABLE dbo.Productos
    (
        ProductoId INT IDENTITY PRIMARY KEY,
        Codigo NVARCHAR(50) NOT NULL UNIQUE,
        Nombre NVARCHAR(150) NOT NULL,
        Descripcion NVARCHAR(250),
        PrecioCompra DECIMAL(18,2) NOT NULL,
        PrecioVenta DECIMAL(18,2) NOT NULL,
        StockMinimo INT NOT NULL DEFAULT 5,
        CategoriaId INT NOT NULL REFERENCES dbo.Categorias(CategoriaId),
        ImagenRuta NVARCHAR(250),
        Activo BIT NOT NULL DEFAULT 1,
        CONSTRAINT CK_Productos_Precios CHECK (PrecioCompra>=0 AND PrecioVenta>=0 AND StockMinimo>=0)
    );
IF OBJECT_ID('dbo.Inventarios','U') IS NULL
    CREATE TABLE dbo.Inventarios
    (
        InventarioId INT IDENTITY PRIMARY KEY,
        ProductoId INT NOT NULL REFERENCES dbo.Productos(ProductoId),
        BodegaId INT NOT NULL REFERENCES dbo.Bodegas(BodegaId),
        Cantidad INT NOT NULL DEFAULT 0,
        FechaActualizacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Inventarios_Producto_Bodega UNIQUE(ProductoId,BodegaId),
        CONSTRAINT CK_Inventarios_Cantidad CHECK(Cantidad>=0)
    );
IF OBJECT_ID('dbo.Ventas','U') IS NULL
    CREATE TABLE dbo.Ventas
    (
        VentaId INT IDENTITY PRIMARY KEY,
        BodegaId INT NOT NULL REFERENCES dbo.Bodegas(BodegaId),
        UsuarioId INT NOT NULL REFERENCES dbo.Usuarios(UsuarioId),
        Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        Total DECIMAL(18,2) NOT NULL,
        MedioPago NVARCHAR(30) NOT NULL,
        Estado NVARCHAR(20) NOT NULL DEFAULT 'Completada',
        CONSTRAINT CK_Ventas_Total CHECK(Total>=0)
    );
IF OBJECT_ID('dbo.DetalleVentas','U') IS NULL
    CREATE TABLE dbo.DetalleVentas
    (
        DetalleVentaId INT IDENTITY PRIMARY KEY,
        VentaId INT NOT NULL REFERENCES dbo.Ventas(VentaId),
        ProductoId INT NOT NULL REFERENCES dbo.Productos(ProductoId),
        Cantidad INT NOT NULL,
        PrecioUnitario DECIMAL(18,2) NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT CK_DetalleVentas_Valores CHECK(Cantidad>0 AND PrecioUnitario>=0 AND Subtotal>=0)
    );
IF OBJECT_ID('dbo.Transferencias','U') IS NULL
    CREATE TABLE dbo.Transferencias
    (
        TransferenciaId INT IDENTITY PRIMARY KEY,
        OrigenBodegaId INT NOT NULL REFERENCES dbo.Bodegas(BodegaId),
        DestinoBodegaId INT NOT NULL REFERENCES dbo.Bodegas(BodegaId),
        UsuarioId INT NOT NULL REFERENCES dbo.Usuarios(UsuarioId),
        Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        Estado NVARCHAR(20) NOT NULL DEFAULT 'Completada',
        CONSTRAINT CK_Transferencias_Diferentes CHECK(OrigenBodegaId<>DestinoBodegaId)
    );
IF OBJECT_ID('dbo.DetalleTransferencias','U') IS NULL
    CREATE TABLE dbo.DetalleTransferencias
    (
        DetalleTransferenciaId INT IDENTITY PRIMARY KEY,
        TransferenciaId INT NOT NULL REFERENCES dbo.Transferencias(TransferenciaId),
        ProductoId INT NOT NULL REFERENCES dbo.Productos(ProductoId),
        Cantidad INT NOT NULL CHECK(Cantidad>0)
    );
IF OBJECT_ID('dbo.MovimientosInventario','U') IS NULL
    CREATE TABLE dbo.MovimientosInventario
    (
        MovimientoId INT IDENTITY PRIMARY KEY,
        ProductoId INT NOT NULL REFERENCES dbo.Productos(ProductoId),
        BodegaId INT NOT NULL REFERENCES dbo.Bodegas(BodegaId),
        UsuarioId INT NULL REFERENCES dbo.Usuarios(UsuarioId),
        Tipo NVARCHAR(30) NOT NULL,
        Cantidad INT NOT NULL CHECK(Cantidad>0),
        Referencia NVARCHAR(80),
        Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
IF OBJECT_ID('dbo.Comprobantes','U') IS NULL
    CREATE TABLE dbo.Comprobantes
    (
        ComprobanteId INT IDENTITY PRIMARY KEY,
        VentaId INT NOT NULL UNIQUE REFERENCES dbo.Ventas(VentaId),
        Serie NVARCHAR(10) NOT NULL DEFAULT 'T001',
        Numero INT NOT NULL,
        TelefonoCliente NVARCHAR(20) NULL,
        EstadoEnvio NVARCHAR(30) NOT NULL DEFAULT 'No enviado',
        Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Comprobantes_SerieNumero UNIQUE(Serie,Numero)
    );

IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE Nombre='Administrador')
    INSERT INTO dbo.Roles(Nombre) VALUES('Administrador');
IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE Nombre='Cajero')
    INSERT INTO dbo.Roles(Nombre) VALUES('Cajero');
IF NOT EXISTS(SELECT 1 FROM dbo.Categorias WHERE Nombre='Abarrotes')
    INSERT INTO dbo.Categorias(Nombre,Descripcion) VALUES('Abarrotes','Productos de consumo diario');
IF NOT EXISTS(SELECT 1 FROM dbo.Bodegas WHERE Nombre='Bodega Central')
    INSERT INTO dbo.Bodegas(Nombre,Direccion,Telefono) VALUES('Bodega Central','Sucursal principal',NULL);

COMMIT TRANSACTION;
SELECT N'POSMultiBodega_BD' AS BaseDeDatos,
       (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS Tablas,
       (SELECT COUNT(*) FROM sys.foreign_keys) AS ClavesForaneas;

