using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    public enum ResultadoRegistrarPrestamo
    {
        Registrado,
        LibroNoEncontrado,
        StockInsuficiente
    }

    public static class PrestamosRepositorio
    {
        public static Dictionary<int, int> ContarPrestamosPorLibro()
        {
            EsquemaSeguridad.AsegurarTablas();
            var conteos = new Dictionary<int, int>();
            using (var db = new BibliotecaContext())
            using (var comando = new SqlCommand(@"SELECT LibroId, SUM(Cantidad)
FROM dbo.PrestamosBiblioteca GROUP BY LibroId;", (SqlConnection)db.Database.Connection))
            {
                db.Database.Connection.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read()) conteos[lector.GetInt32(0)] = lector.GetInt32(1);
                }
            }
            return conteos;
        }

        public static ResultadoRegistrarPrestamo Registrar(IEnumerable<ItemCarritoPrestamoModel> lineas, int duracionDias, string usuario)
        {
            EsquemaSeguridad.AsegurarTablas();
            var cantidades = lineas
                .GroupBy(linea => linea.LibroId)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(linea => linea.Cantidad));
            using (var db = new BibliotecaContext())
            {
                db.Database.Connection.Open();
                using (var transaccion = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var libros = new List<LibroModel>();
                    foreach (var par in cantidades)
                    {
                        var libro = db.Libros.FirstOrDefault(l => l.Id == par.Key);
                        if (libro == null)
                        {
                            transaccion.Rollback();
                            return ResultadoRegistrarPrestamo.LibroNoEncontrado;
                        }
                        if (par.Value < 1 || libro.Stock < par.Value)
                        {
                            transaccion.Rollback();
                            return ResultadoRegistrarPrestamo.StockInsuficiente;
                        }
                        libro.Stock -= par.Value;
                        libros.Add(libro);
                    }
                    db.SaveChanges();

                    var conexion = (SqlConnection)db.Database.Connection;
                    var transaccionSql = (SqlTransaction)transaccion.UnderlyingTransaction;
                    Guid grupoPrestamo = Guid.NewGuid();
                    foreach (var libro in libros)
                    {
                        using (var comando = new SqlCommand(@"DECLARE @fechaPrestamo DATETIME = GETDATE();
INSERT INTO dbo.PrestamosBiblioteca
(GrupoPrestamo, LibroId, TituloLibro, Autor, Usuario, Cantidad, FechaHoraPrestamo, FechaHoraDevolucionEsperada, Estado)
VALUES (@grupo, @libroId, @titulo, @autor, @usuario, @cantidad, @fechaPrestamo, DATEADD(day, @dias, @fechaPrestamo), N'Activo');", conexion, transaccionSql))
                        {
                            comando.Parameters.Add("@grupo", SqlDbType.UniqueIdentifier).Value = grupoPrestamo;
                            comando.Parameters.Add("@libroId", SqlDbType.Int).Value = libro.Id;
                            comando.Parameters.Add("@titulo", SqlDbType.NVarChar, 100).Value = libro.Titulo;
                            comando.Parameters.Add("@autor", SqlDbType.NVarChar, 80).Value = libro.Autor;
                            comando.Parameters.Add("@usuario", SqlDbType.NVarChar, 80).Value = usuario;
                            comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidades[libro.Id];
                            comando.Parameters.Add("@dias", SqlDbType.Int).Value = duracionDias;
                            comando.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    return ResultadoRegistrarPrestamo.Registrado;
                }
            }
        }

        public static List<PrestamoActualModel> ListarActuales()
        {
            EsquemaSeguridad.AsegurarTablas();
            var prestamos = new List<PrestamoActualModel>();
            using (var db = new BibliotecaContext())
            using (var comando = new SqlCommand(@"SELECT Id, LibroId, TituloLibro, Autor, Usuario, Cantidad,
FechaHoraPrestamo, FechaHoraDevolucionEsperada
FROM dbo.PrestamosBiblioteca WHERE Estado = N'Activo'
ORDER BY FechaHoraDevolucionEsperada, FechaHoraPrestamo DESC;", (SqlConnection)db.Database.Connection))
            {
                db.Database.Connection.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        prestamos.Add(new PrestamoActualModel
                        {
                            Id = lector.GetInt32(0),
                            LibroId = lector.GetInt32(1),
                            TituloLibro = lector.GetString(2),
                            Autor = lector.GetString(3),
                            Usuario = lector.GetString(4),
                            Cantidad = lector.GetInt32(5),
                            FechaHoraPrestamo = lector.GetDateTime(6),
                            FechaHoraDevolucionEsperada = lector.GetDateTime(7)
                        });
                    }
                }
            }
            return prestamos;
        }

        public static List<PrestamoActualModel> ListarHistorial(string usuario)
        {
            EsquemaSeguridad.AsegurarTablas();
            var prestamos = new List<PrestamoActualModel>();
            using (var db = new BibliotecaContext())
            using (var comando = new SqlCommand(@"SELECT Id, LibroId, TituloLibro, Autor, Usuario, Cantidad,
FechaHoraPrestamo, FechaHoraDevolucionEsperada, FechaHoraDevolucion, Estado
FROM dbo.PrestamosBiblioteca
WHERE Usuario = @usuario
ORDER BY FechaHoraPrestamo DESC;", (SqlConnection)db.Database.Connection))
            {
                comando.Parameters.Add("@usuario", SqlDbType.NVarChar, 80).Value = usuario;
                db.Database.Connection.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        prestamos.Add(new PrestamoActualModel
                        {
                            Id = lector.GetInt32(0),
                            LibroId = lector.GetInt32(1),
                            TituloLibro = lector.GetString(2),
                            Autor = lector.GetString(3),
                            Usuario = lector.GetString(4),
                            Cantidad = lector.GetInt32(5),
                            FechaHoraPrestamo = lector.GetDateTime(6),
                            FechaHoraDevolucionEsperada = lector.GetDateTime(7),
                            FechaHoraDevolucion = lector.IsDBNull(8) ? (DateTime?)null : lector.GetDateTime(8),
                            Estado = lector.GetString(9)
                        });
                    }
                }
            }
            return prestamos;
        }

        public static bool Devolver(int prestamoId)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var db = new BibliotecaContext())
            {
                db.Database.Connection.Open();
                using (var transaccion = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var conexion = (SqlConnection)db.Database.Connection;
                    var transaccionSql = (SqlTransaction)transaccion.UnderlyingTransaction;
                    int libroId;
                    int cantidad;
                    using (var buscar = new SqlCommand(@"SELECT LibroId, Cantidad FROM dbo.PrestamosBiblioteca WITH (UPDLOCK, HOLDLOCK)
WHERE Id = @id AND Estado = N'Activo';", conexion, transaccionSql))
                    {
                        buscar.Parameters.Add("@id", SqlDbType.Int).Value = prestamoId;
                        using (var lector = buscar.ExecuteReader(CommandBehavior.SingleRow))
                        {
                            if (!lector.Read())
                            {
                                transaccion.Rollback();
                                return false;
                            }
                            libroId = lector.GetInt32(0);
                            cantidad = lector.GetInt32(1);
                        }
                    }

                    var libro = db.Libros.FirstOrDefault(l => l.Id == libroId);
                    if (libro != null)
                    {
                        libro.Stock += cantidad;
                        db.SaveChanges();
                    }

                    using (var actualizar = new SqlCommand(@"UPDATE dbo.PrestamosBiblioteca
SET Estado = N'Devuelto', FechaHoraDevolucion = GETDATE()
WHERE Id = @id AND Estado = N'Activo';", conexion, transaccionSql))
                    {
                        actualizar.Parameters.Add("@id", SqlDbType.Int).Value = prestamoId;
                        if (actualizar.ExecuteNonQuery() != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }
    }
}
