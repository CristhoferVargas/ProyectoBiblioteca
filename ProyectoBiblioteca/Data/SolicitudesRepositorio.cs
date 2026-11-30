using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
    // a los nombres de tablas y columnas de este proyecto.
    public static class SolicitudesRepositorio
    {
        private static string CadenaConexion
        {
            get { return ConfigurationManager.ConnectionStrings["BibliotecaContext"].ConnectionString; }
        }

        public static void Agregar(SolicitudModel solicitud)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(@"INSERT INTO dbo.Solicitudes (Titulo, Autor, StockSolicitado, Solicitante)
VALUES (@titulo, @autor, @stock, @solicitante);", conexion))
            {
                comando.Parameters.Add("@titulo", SqlDbType.NVarChar, 100).Value = solicitud.Titulo;
                comando.Parameters.Add("@autor", SqlDbType.NVarChar, 80).Value = solicitud.Autor;
                comando.Parameters.Add("@stock", SqlDbType.Int).Value = solicitud.StockSolicitado;
                comando.Parameters.Add("@solicitante", SqlDbType.NVarChar, 80).Value = solicitud.Solicitante;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static List<SolicitudModel> Listar()
        {
            EsquemaSeguridad.AsegurarTablas();
            var solicitudes = new List<SolicitudModel>();
            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(@"SELECT Id, Titulo, Autor, StockSolicitado, Solicitante, FechaSolicitud, Estado
FROM dbo.Solicitudes ORDER BY CASE WHEN Estado = N'Pendiente' THEN 0 ELSE 1 END, FechaSolicitud DESC;", conexion))
            {
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        solicitudes.Add(new SolicitudModel
                        {
                            Id = lector.GetInt32(0),
                            Titulo = lector.GetString(1),
                            Autor = lector.GetString(2),
                            StockSolicitado = lector.GetInt32(3),
                            Solicitante = lector.GetString(4),
                            FechaSolicitud = lector.GetDateTime(5),
                            Estado = lector.GetString(6)
                        });
                    }
                }
            }
            return solicitudes;
        }

        public static bool Aceptar(int id)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var db = new BibliotecaContext())
            {
                db.Database.Connection.Open();
                using (var transaccion = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var conexion = (SqlConnection)db.Database.Connection;
                    var transaccionSql = (SqlTransaction)transaccion.UnderlyingTransaction;
                    string titulo;
                    string autor;
                    int stock;
                    using (var buscar = new SqlCommand(@"SELECT Titulo, Autor, StockSolicitado, Estado
FROM dbo.Solicitudes WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id;", conexion, transaccionSql))
                    {
                        buscar.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (var lector = buscar.ExecuteReader(CommandBehavior.SingleRow))
                        {
                            if (!lector.Read() || lector.GetString(3) != "Pendiente")
                            {
                                transaccion.Rollback();
                                return false;
                            }
                            titulo = lector.GetString(0);
                            autor = lector.GetString(1);
                            stock = lector.GetInt32(2);
                        }
                    }

                    // Entity Framework aplica el mapeo real de la entidad LibroModel
                    // y evita asumir el nombre físico de la columna de existencias.
                    db.Libros.Add(new LibroModel { Titulo = titulo, Autor = autor, Stock = stock });
                    db.SaveChanges();

                    using (var actualizar = new SqlCommand("UPDATE dbo.Solicitudes SET Estado = N'Aceptada' WHERE Id = @id AND Estado = N'Pendiente';", conexion, transaccionSql))
                    {
                        actualizar.Parameters.Add("@id", SqlDbType.Int).Value = id;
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

        public static bool Rechazar(int id)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(@"UPDATE dbo.Solicitudes SET Estado = N'Rechazada'
WHERE Id = @id AND Estado = N'Pendiente';", conexion))
            {
                comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }
    }
}
