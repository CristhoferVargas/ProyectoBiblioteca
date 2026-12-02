/*
    Base de datos inicial para Sistema de Gestión de Biblioteca Escolar.
    Servidor esperado: (localdb)\MSSQLLocalDB
    Base creada: BibliotecaEscolar

    Este script crea la base si no existe, crea las tablas que falten y agrega
    datos iniciales sin borrar información existente. Ejecútelo desde SQL Server
    Management Studio conectado a (localdb)\MSSQLLocalDB.

    Asistencia de IA: borrador generado con ChatGPT y revisado para coincidir
    con los modelos, repositorios y el inicializador actuales del proyecto.
*/

USE master;
GO

IF DB_ID(N'BibliotecaEscolar') IS NULL
BEGIN
    CREATE DATABASE BibliotecaEscolar;
END;
GO

USE BibliotecaEscolar;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

/* Catálogo. LibroModel.Id mapea a IdLibro y LibroModel.Stock a CantidadDisponible. */
IF OBJECT_ID(N'dbo.Libros', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Libros
    (
        IdLibro INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Libros PRIMARY KEY,
        Titulo NVARCHAR(100) NOT NULL,
        Autor NVARCHAR(80) NOT NULL,
        ISBN NVARCHAR(20) NOT NULL,
        IdCategoria INT NULL,
        CantidadTotal INT NULL,
        CantidadDisponible INT NOT NULL
            CONSTRAINT DF_Libros_CantidadDisponible DEFAULT (0),
        Categoria NVARCHAR(60) NOT NULL,
        CONSTRAINT CK_Libros_CantidadDisponible
            CHECK (CantidadDisponible BETWEEN 0 AND 10000)
    );
END;

/* Perfiles de estudiantes y profesores. */
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Usuarios PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL,
        Cedula NVARCHAR(30) NOT NULL,
        Correo NVARCHAR(100) NOT NULL,
        TipoUsuario NVARCHAR(MAX) NOT NULL,
        Estado NVARCHAR(MAX) NULL
    );
END;

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Usuarios')
      AND name = N'IX_Usuarios_Cedula'
)
BEGIN
    CREATE UNIQUE INDEX IX_Usuarios_Cedula ON dbo.Usuarios(Cedula);
END;

/* Cuentas y roles. La aplicación crea el primer Admin desde su pantalla de inicio. */
IF OBJECT_ID(N'dbo.CuentasAcceso', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CuentasAcceso
    (
        Id INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_CuentasAcceso PRIMARY KEY,
        Usuario NVARCHAR(80) NOT NULL,
        PasswordHash NVARCHAR(128) NOT NULL,
        PasswordSalt NVARCHAR(128) NOT NULL,
        Rol NVARCHAR(20) NOT NULL,
        Cedula NVARCHAR(30) NULL,
        CONSTRAINT UQ_CuentasAcceso_Usuario UNIQUE (Usuario),
        CONSTRAINT CK_CuentasAcceso_Rol CHECK (Rol IN (N'Admin', N'Usuario'))
    );

    CREATE UNIQUE INDEX UX_CuentasAcceso_Cedula
        ON dbo.CuentasAcceso(Cedula)
        WHERE Cedula IS NOT NULL;
END;

/* Solicitudes de libros enviadas por cuentas Usuario. */
IF OBJECT_ID(N'dbo.Solicitudes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Solicitudes
    (
        Id INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Solicitudes PRIMARY KEY,
        Titulo NVARCHAR(100) NOT NULL,
        Autor NVARCHAR(80) NOT NULL,
        ISBN NVARCHAR(20) NOT NULL,
        Categoria NVARCHAR(60) NOT NULL,
        StockSolicitado INT NOT NULL,
        Solicitante NVARCHAR(80) NOT NULL,
        FechaSolicitud DATETIME NOT NULL
            CONSTRAINT DF_Solicitudes_Fecha DEFAULT (GETDATE()),
        Estado NVARCHAR(20) NOT NULL
            CONSTRAINT DF_Solicitudes_Estado DEFAULT (N'Pendiente'),
        CONSTRAINT CK_Solicitudes_Stock
            CHECK (StockSolicitado BETWEEN 1 AND 10000),
        CONSTRAINT CK_Solicitudes_Estado
            CHECK (Estado IN (N'Pendiente', N'Aceptada', N'Rechazada'))
    );
END;

/* Cada libro de un carrito ocupa una fila; GrupoPrestamo identifica el carrito. */
IF OBJECT_ID(N'dbo.PrestamosBiblioteca', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrestamosBiblioteca
    (
        Id INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PrestamosBiblioteca PRIMARY KEY,
        GrupoPrestamo UNIQUEIDENTIFIER NOT NULL,
        LibroId INT NOT NULL,
        TituloLibro NVARCHAR(100) NOT NULL,
        Autor NVARCHAR(80) NOT NULL,
        Usuario NVARCHAR(80) NOT NULL,
        Cantidad INT NOT NULL,
        FechaHoraPrestamo DATETIME NOT NULL,
        FechaHoraDevolucionEsperada DATETIME NOT NULL,
        FechaHoraDevolucion DATETIME NULL,
        Estado NVARCHAR(20) NOT NULL
            CONSTRAINT DF_PrestamosBiblioteca_Estado DEFAULT (N'Activo'),
        CONSTRAINT CK_PrestamosBiblioteca_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CK_PrestamosBiblioteca_Estado
            CHECK (Estado IN (N'Activo', N'Devuelto'))
    );

    CREATE INDEX IX_PrestamosBiblioteca_Estado_Fecha
        ON dbo.PrestamosBiblioteca(Estado, FechaHoraDevolucionEsperada);
    CREATE INDEX IX_PrestamosBiblioteca_Grupo
        ON dbo.PrestamosBiblioteca(GrupoPrestamo);
END;

/* Perfiles ficticios de muestra que el proyecto también carga en una base nueva. */
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Cedula = N'101110111')
BEGIN
    INSERT INTO dbo.Usuarios (Nombre, Cedula, Correo, TipoUsuario, Estado)
    VALUES (N'María Gómez', N'101110111', N'maria@mail.com', N'Estudiante', N'Nuevo Usuario');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Cedula = N'202220222')
BEGIN
    INSERT INTO dbo.Usuarios (Nombre, Cedula, Correo, TipoUsuario, Estado)
    VALUES (N'Carlos Pérez', N'202220222', N'carlos@mail.com', N'Profesor', N'Regular');
END;

/* Catálogo de demostración. Se insertan únicamente ISBN que aún no existan. */
DECLARE @Catalogo TABLE
(
    Titulo NVARCHAR(100),
    Autor NVARCHAR(80),
    ISBN NVARCHAR(20),
    Categoria NVARCHAR(60),
    Stock INT
);

INSERT INTO @Catalogo (Titulo, Autor, ISBN, Categoria, Stock)
VALUES
(N'The Great Gatsby', N'F. Scott Fitzgerald', N'9780743273565', N'Clásico', 4),
(N'Pride and Prejudice', N'Jane Austen', N'9780141439518', N'Romance clásico', 3),
(N'1984', N'George Orwell', N'9780451524935', N'Ciencia ficción', 5),
(N'Animal Farm', N'George Orwell', N'9780452284241', N'Ficción política', 4),
(N'Fahrenheit 451', N'Ray Bradbury', N'9781451673319', N'Ciencia ficción', 3),
(N'The Book Thief', N'Markus Zusak', N'9780375842207', N'Novela histórica', 3),
(N'The Catcher in the Rye', N'J. D. Salinger', N'9780316769532', N'Novela juvenil', 4),
(N'Harry Potter and the Sorcerer''s Stone', N'J. K. Rowling', N'9780590353427', N'Fantasía', 6),
(N'Lord of the Flies', N'William Golding', N'9780399501487', N'Novela clásica', 3),
(N'The Hobbit', N'J. R. R. Tolkien', N'9780547928227', N'Fantasía', 4),
(N'Dracula', N'Bram Stoker', N'9780141439846', N'Terror clásico', 2),
(N'Frankenstein', N'Mary Shelley', N'9780141439471', N'Terror clásico', 3),
(N'Crime and Punishment', N'Fyodor Dostoevsky', N'9780140449136', N'Novela clásica', 2),
(N'To Kill a Mockingbird', N'Harper Lee', N'9780061120084', N'Ficción histórica', 4),
(N'The Outsiders', N'S. E. Hinton', N'9780142407332', N'Novela juvenil', 4),
(N'Alice''s Adventures in Wonderland', N'Lewis Carroll', N'9780141439761', N'Fantasía clásica', 3),
(N'Diary of a Wimpy Kid', N'Jeff Kinney', N'9781419741852', N'Humor juvenil', 5),
(N'The Hunger Games', N'Suzanne Collins', N'9780439023481', N'Ciencia ficción juvenil', 5),
(N'A Little Princess', N'Frances Hodgson Burnett', N'9780141321127', N'Literatura infantil', 3),
(N'The Count of Monte Cristo', N'Alexandre Dumas', N'9780140449266', N'Aventura clásica', 2);

INSERT INTO dbo.Libros (Titulo, Autor, ISBN, Categoria, CantidadDisponible)
SELECT c.Titulo, c.Autor, c.ISBN, c.Categoria, c.Stock
FROM @Catalogo AS c
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Libros AS l
    WHERE UPPER(LTRIM(RTRIM(l.ISBN))) = UPPER(LTRIM(RTRIM(c.ISBN)))
);

COMMIT TRANSACTION;
GO

/* Resumen de comprobación al terminar. */
SELECT N'Libros' AS Tabla, COUNT(*) AS Registros FROM dbo.Libros
UNION ALL SELECT N'Usuarios', COUNT(*) FROM dbo.Usuarios
UNION ALL SELECT N'CuentasAcceso', COUNT(*) FROM dbo.CuentasAcceso
UNION ALL SELECT N'Solicitudes', COUNT(*) FROM dbo.Solicitudes
UNION ALL SELECT N'PrestamosBiblioteca', COUNT(*) FROM dbo.PrestamosBiblioteca;
GO
