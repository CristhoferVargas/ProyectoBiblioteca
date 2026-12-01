using System;
using System.Data.Entity;
using ProyectoBiblioteca.Data;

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
                    db.Database.ExecuteSqlCommand(@"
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
        StockSolicitado INT NOT NULL,
        Solicitante NVARCHAR(80) NOT NULL,
        FechaSolicitud DATETIME NOT NULL CONSTRAINT DF_Solicitudes_Fecha DEFAULT (GETDATE()),
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Solicitudes_Estado DEFAULT (N'Pendiente'),
        CONSTRAINT CK_Solicitudes_Stock CHECK (StockSolicitado BETWEEN 1 AND 10000),
        CONSTRAINT CK_Solicitudes_Estado CHECK (Estado IN (N'Pendiente', N'Aceptada', N'Rechazada'))
    );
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
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Prestamos_Estado DEFAULT (N'Activo'),
        CONSTRAINT CK_Prestamos_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CK_Prestamos_Estado CHECK (Estado IN (N'Activo', N'Devuelto'))
    );
    CREATE INDEX IX_PrestamosBiblioteca_Estado_Fecha ON dbo.PrestamosBiblioteca(Estado, FechaHoraDevolucionEsperada);
    CREATE INDEX IX_PrestamosBiblioteca_Grupo ON dbo.PrestamosBiblioteca(GrupoPrestamo);
END;");
                }

                _tablasListas = true;
            }
        }
    }
}
