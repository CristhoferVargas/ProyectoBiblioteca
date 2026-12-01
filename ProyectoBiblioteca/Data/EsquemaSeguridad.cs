using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    internal static class EsquemaSeguridad
    {
        private static readonly object Candado = new object();
        private static bool _tablasListas;

        public static void AsegurarTablas()
        {
            if (_tablasListas) return;

            lock (Candado)
            {
                if (_tablasListas) return;

                using (var db = new BibliotecaContext())
                {
                    // En una instalación nueva crea la base una sola vez. Si ya existe,
                    // conserva sus tablas y datos y aplica únicamente los ALTER/CREATE de abajo.
                    if (!db.Database.Exists())
                    {
                        db.Database.Create();
                        AgregarDatosIniciales(db);
                    }

                    // Asegura las columnas en lotes separados antes de cualquier
                    // consulta EF que proyecte el modelo completo de LibroModel.
                    db.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Libros', N'ISBN') IS NULL
    ALTER TABLE dbo.Libros ADD ISBN NVARCHAR(20) NULL;");
                    db.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Libros', N'Categoria') IS NULL
    ALTER TABLE dbo.Libros ADD Categoria NVARCHAR(60) NULL;");
                    db.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL
    UPDATE dbo.Libros SET ISBN = N'SIN-ISBN' WHERE ISBN IS NULL OR LTRIM(RTRIM(ISBN)) = N'';");
                    db.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL
    UPDATE dbo.Libros SET Categoria = N'Sin categoría' WHERE Categoria IS NULL OR LTRIM(RTRIM(Categoria)) = N'';");

                    db.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Libros', N'ISBN') IS NULL
        ALTER TABLE dbo.Libros ADD ISBN NVARCHAR(20) NULL;
    IF COL_LENGTH(N'dbo.Libros', N'Categoria') IS NULL
        ALTER TABLE dbo.Libros ADD Categoria NVARCHAR(60) NULL;

    -- SQL Server compila el lote antes de aplicar el ALTER; usar SQL dinámico
    -- para que estas columnas se resuelvan después de haber sido agregadas.
    EXEC(N'UPDATE dbo.Libros SET ISBN = N''SIN-ISBN'' WHERE ISBN IS NULL OR LTRIM(RTRIM(ISBN)) = N'''';');
    EXEC(N'UPDATE dbo.Libros SET Categoria = N''Sin categoría'' WHERE Categoria IS NULL OR LTRIM(RTRIM(Categoria)) = N'''';');
END;

IF OBJECT_ID(N'dbo.CuentasAcceso', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CuentasAcceso (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Usuario NVARCHAR(80) NOT NULL,
        PasswordHash NVARCHAR(128) NOT NULL,
        PasswordSalt NVARCHAR(128) NOT NULL,
        Rol NVARCHAR(20) NOT NULL,
        Cedula NVARCHAR(30) NULL,
        CONSTRAINT UQ_CuentasAcceso_Usuario UNIQUE (Usuario),
        CONSTRAINT CK_CuentasAcceso_Rol CHECK (Rol IN (N'Admin', N'Usuario'))
    );
    CREATE UNIQUE INDEX UX_CuentasAcceso_Cedula ON dbo.CuentasAcceso(Cedula) WHERE Cedula IS NOT NULL;
END;

IF OBJECT_ID(N'dbo.Solicitudes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Solicitudes (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Titulo NVARCHAR(100) NOT NULL,
        Autor NVARCHAR(80) NOT NULL,
        ISBN NVARCHAR(20) NOT NULL,
        Categoria NVARCHAR(60) NOT NULL,
        StockSolicitado INT NOT NULL,
        Solicitante NVARCHAR(80) NOT NULL,
        FechaSolicitud DATETIME NOT NULL CONSTRAINT DF_Solicitudes_Fecha DEFAULT (GETDATE()),
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Solicitudes_Estado DEFAULT (N'Pendiente'),
        CONSTRAINT CK_Solicitudes_Stock CHECK (StockSolicitado BETWEEN 1 AND 10000),
        CONSTRAINT CK_Solicitudes_Estado CHECK (Estado IN (N'Pendiente', N'Aceptada', N'Rechazada'))
    );
END;

IF OBJECT_ID(N'dbo.Solicitudes', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Solicitudes', N'ISBN') IS NULL
        ALTER TABLE dbo.Solicitudes ADD ISBN NVARCHAR(20) NULL;
    IF COL_LENGTH(N'dbo.Solicitudes', N'Categoria') IS NULL
        ALTER TABLE dbo.Solicitudes ADD Categoria NVARCHAR(60) NULL;
    EXEC(N'UPDATE dbo.Solicitudes SET ISBN = N''SIN-ISBN'' WHERE ISBN IS NULL OR LTRIM(RTRIM(ISBN)) = N'''';');
    EXEC(N'UPDATE dbo.Solicitudes SET Categoria = N''Sin categoría'' WHERE Categoria IS NULL OR LTRIM(RTRIM(Categoria)) = N'''';');
END;

IF OBJECT_ID(N'dbo.PrestamosBiblioteca', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrestamosBiblioteca (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        GrupoPrestamo UNIQUEIDENTIFIER NOT NULL,
        LibroId INT NOT NULL,
        TituloLibro NVARCHAR(100) NOT NULL,
        Autor NVARCHAR(80) NOT NULL,
        Usuario NVARCHAR(80) NOT NULL,
        Cantidad INT NOT NULL,
        FechaHoraPrestamo DATETIME NOT NULL,
        FechaHoraDevolucionEsperada DATETIME NOT NULL,
        FechaHoraDevolucion DATETIME NULL,
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_PrestamosBiblioteca_Estado DEFAULT (N'Activo'),
        CONSTRAINT CK_PrestamosBiblioteca_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CK_PrestamosBiblioteca_Estado CHECK (Estado IN (N'Activo', N'Devuelto'))
    );
    CREATE INDEX IX_PrestamosBiblioteca_Estado_Fecha ON dbo.PrestamosBiblioteca(Estado, FechaHoraDevolucionEsperada);
    CREATE INDEX IX_PrestamosBiblioteca_Grupo ON dbo.PrestamosBiblioteca(GrupoPrestamo);
END;");
                    SembrarLibrosDeCatalogo(db);
                }

                _tablasListas = true;
            }
        }

        // Libros y ISBN de ediciones reales verificados en catálogos editoriales.
        // El stock inicial es dato de demostración y puede ajustarse desde el inventario.
        private static void SembrarLibrosDeCatalogo(BibliotecaContext db)
        {
            var isbnsExistentes = new HashSet<string>(
                db.Libros.Select(libro => libro.ISBN).ToList(), StringComparer.OrdinalIgnoreCase);

            var catalogo = new[]
            {
                new LibroModel { Titulo = "The Great Gatsby", Autor = "F. Scott Fitzgerald", ISBN = "9780743273565", Categoria = "Clásico", Stock = 4 },
                new LibroModel { Titulo = "Pride and Prejudice", Autor = "Jane Austen", ISBN = "9780141439518", Categoria = "Romance clásico", Stock = 3 },
                new LibroModel { Titulo = "1984", Autor = "George Orwell", ISBN = "9780451524935", Categoria = "Ciencia ficción", Stock = 5 },
                new LibroModel { Titulo = "Animal Farm", Autor = "George Orwell", ISBN = "9780452284241", Categoria = "Ficción política", Stock = 4 },
                new LibroModel { Titulo = "Fahrenheit 451", Autor = "Ray Bradbury", ISBN = "9781451673319", Categoria = "Ciencia ficción", Stock = 3 },
                new LibroModel { Titulo = "The Book Thief", Autor = "Markus Zusak", ISBN = "9780375842207", Categoria = "Novela histórica", Stock = 3 },
                new LibroModel { Titulo = "The Catcher in the Rye", Autor = "J. D. Salinger", ISBN = "9780316769532", Categoria = "Novela juvenil", Stock = 4 },
                new LibroModel { Titulo = "Harry Potter and the Sorcerer's Stone", Autor = "J. K. Rowling", ISBN = "9780590353427", Categoria = "Fantasía", Stock = 6 },
                new LibroModel { Titulo = "Lord of the Flies", Autor = "William Golding", ISBN = "9780399501487", Categoria = "Novela clásica", Stock = 3 },
                new LibroModel { Titulo = "The Hobbit", Autor = "J. R. R. Tolkien", ISBN = "9780547928227", Categoria = "Fantasía", Stock = 4 },
                new LibroModel { Titulo = "Dracula", Autor = "Bram Stoker", ISBN = "9780141439846", Categoria = "Terror clásico", Stock = 2 },
                new LibroModel { Titulo = "Frankenstein", Autor = "Mary Shelley", ISBN = "9780141439471", Categoria = "Terror clásico", Stock = 3 },
                new LibroModel { Titulo = "Crime and Punishment", Autor = "Fyodor Dostoevsky", ISBN = "9780140449136", Categoria = "Novela clásica", Stock = 2 },
                new LibroModel { Titulo = "To Kill a Mockingbird", Autor = "Harper Lee", ISBN = "9780061120084", Categoria = "Ficción histórica", Stock = 4 },
                new LibroModel { Titulo = "The Outsiders", Autor = "S. E. Hinton", ISBN = "9780142407332", Categoria = "Novela juvenil", Stock = 4 },
                new LibroModel { Titulo = "Alice's Adventures in Wonderland", Autor = "Lewis Carroll", ISBN = "9780141439761", Categoria = "Fantasía clásica", Stock = 3 },
                new LibroModel { Titulo = "Diary of a Wimpy Kid", Autor = "Jeff Kinney", ISBN = "9781419741852", Categoria = "Humor juvenil", Stock = 5 },
                new LibroModel { Titulo = "The Hunger Games", Autor = "Suzanne Collins", ISBN = "9780439023481", Categoria = "Ciencia ficción juvenil", Stock = 5 },
                new LibroModel { Titulo = "A Little Princess", Autor = "Frances Hodgson Burnett", ISBN = "9780141321127", Categoria = "Literatura infantil", Stock = 3 },
                new LibroModel { Titulo = "The Count of Monte Cristo", Autor = "Alexandre Dumas", ISBN = "9780140449266", Categoria = "Aventura clásica", Stock = 2 }
            };

            foreach (var libro in catalogo)
            {
                if (isbnsExistentes.Add(libro.ISBN)) db.Libros.Add(libro);
            }

            db.SaveChanges();
        }

        private static void AgregarDatosIniciales(BibliotecaContext db)
        {
            db.Usuarios.Add(new UsuarioModel
            {
                Cedula = "101110111",
                Nombre = "María Gómez",
                Correo = "maria@mail.com",
                TipoUsuario = "Estudiante",
                Estado = "Nuevo Usuario"
            });
            db.Usuarios.Add(new UsuarioModel
            {
                Cedula = "202220222",
                Nombre = "Carlos Pérez",
                Correo = "carlos@mail.com",
                TipoUsuario = "Profesor",
                Estado = "Regular"
            });
            db.SaveChanges();
        }
    }
}
