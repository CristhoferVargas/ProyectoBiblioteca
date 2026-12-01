using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Configuration;
using System.Linq;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    public enum ResultadoCrearCuentaUsuario
    {
        Creada,
        CuentaExistente
    }

    public enum ResultadoValidacionLogin
    {
        Correcto,
        UsuarioIncorrecto,
        ContrasenaIncorrecta
    }

    public static class CuentasRepositorio
    {
        private const int IteracionesHash = 150000;
        private static string CadenaConexion
        {
            get { return ConfigurationManager.ConnectionStrings["BibliotecaContext"].ConnectionString; }
        }

        public static bool HayAdministrador()
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand("SELECT COUNT(1) FROM dbo.CuentasAcceso WHERE Rol = N'Admin';", conexion))
            {
                conexion.Open();
                return Convert.ToInt32(comando.ExecuteScalar()) > 0;
            }
        }

        public static bool CrearAdministrador(string usuario, string password)
        {
            EsquemaSeguridad.AsegurarTablas();
            byte[] salt;
            byte[] hash;
            CrearHash(password, out salt, out hash);

            using (var conexion = new SqlConnection(CadenaConexion))
            {
                conexion.Open();
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var verificar = new SqlCommand("SELECT COUNT(1) FROM dbo.CuentasAcceso WITH (UPDLOCK, HOLDLOCK) WHERE Rol = N'Admin';", conexion, transaccion))
                    {
                        if (Convert.ToInt32(verificar.ExecuteScalar()) > 0)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    using (var verificarUsuario = new SqlCommand("SELECT COUNT(1) FROM dbo.CuentasAcceso WITH (UPDLOCK, HOLDLOCK) WHERE Usuario = @usuario;", conexion, transaccion))
                    {
                        verificarUsuario.Parameters.Add("@usuario", SqlDbType.NVarChar, 80).Value = usuario;
                        if (Convert.ToInt32(verificarUsuario.ExecuteScalar()) > 0)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    using (var insertar = new SqlCommand(@"INSERT INTO dbo.CuentasAcceso (Usuario, PasswordHash, PasswordSalt, Rol, Cedula)
VALUES (@usuario, @hash, @salt, N'Admin', NULL);", conexion, transaccion))
                    {
                        AgregarParametrosCuenta(insertar, usuario, salt, hash);
                        insertar.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }

        public static string NormalizarCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula)) return string.Empty;
            return System.Text.RegularExpressions.Regex.Replace(cedula.Trim(), @"[\s\-.]", string.Empty);
        }

        public static ResultadoCrearCuentaUsuario CrearCuentaUsuario(CrearCuentaUsuarioModel modelo)
        {
            EsquemaSeguridad.AsegurarTablas();
            string cedula = NormalizarCedula(modelo.Cedula);
            byte[] salt;
            byte[] hash;
            CrearHash(modelo.Password, out salt, out hash);

            using (var db = new BibliotecaContext())
            {
                db.Database.Connection.Open();
                using (var transaccion = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var conexion = (SqlConnection)db.Database.Connection;
                    var transaccionSql = (SqlTransaction)transaccion.UnderlyingTransaction;

                    using (var verificarCuenta = new SqlCommand(@"SELECT COUNT(1) FROM dbo.CuentasAcceso WITH (UPDLOCK, HOLDLOCK)
WHERE REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(Cedula)), N'-', N''), N' ', N''), N'.', N'') = @cedula;", conexion, transaccionSql))
                    {
                        verificarCuenta.Parameters.Add("@cedula", SqlDbType.NVarChar, 30).Value = cedula;
                        if (Convert.ToInt32(verificarCuenta.ExecuteScalar()) > 0)
                        {
                            transaccion.Rollback();
                            return ResultadoCrearCuentaUsuario.CuentaExistente;
                        }
                    }

                    // Se consulta por Entity Framework para respetar el mapeo de Usuarios.
                    bool perfilExiste = db.Usuarios.Select(u => u.Cedula).ToList()
                        .Any(c => NormalizarCedula(c) == cedula);
                    if (!perfilExiste)
                    {
                        db.Usuarios.Add(new UsuarioModel
                        {
                            Nombre = modelo.Nombre.Trim(),
                            Cedula = cedula,
                            Correo = modelo.Correo.Trim(),
                            TipoUsuario = modelo.TipoUsuario,
                            Estado = "Nuevo Usuario"
                        });
                        db.SaveChanges();
                    }

                    using (var insertar = new SqlCommand(@"INSERT INTO dbo.CuentasAcceso (Usuario, PasswordHash, PasswordSalt, Rol, Cedula)
VALUES (@usuario, @hash, @salt, N'Usuario', @cedula);", conexion, transaccionSql))
                    {
                        AgregarParametrosCuenta(insertar, cedula, salt, hash);
                        insertar.Parameters.Add("@cedula", SqlDbType.NVarChar, 30).Value = cedula;
                        insertar.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return ResultadoCrearCuentaUsuario.Creada;
                }
            }
        }

        public static ResultadoValidacionLogin ValidarCredenciales(string usuario, string password, out string rol)
        {
            rol = null;
            EsquemaSeguridad.AsegurarTablas();
            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(@"SELECT cuenta.PasswordHash, cuenta.PasswordSalt, cuenta.Rol
FROM dbo.CuentasAcceso AS cuenta
WHERE cuenta.Usuario = @usuario OR (cuenta.Rol = N'Usuario' AND (
       REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(cuenta.Cedula)), N'-', N''), N' ', N''), N'.', N'') = @cedula
       OR REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(cuenta.Usuario)), N'-', N''), N' ', N''), N'.', N'') = @cedula))
ORDER BY CASE WHEN cuenta.Usuario = @usuario THEN 0 ELSE 1 END;", conexion))
            {
                comando.Parameters.Add("@usuario", SqlDbType.NVarChar, 80).Value = usuario;
                comando.Parameters.Add("@cedula", SqlDbType.NVarChar, 30).Value = NormalizarCedula(usuario);
                conexion.Open();
                using (var lector = comando.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!lector.Read()) return ResultadoValidacionLogin.UsuarioIncorrecto;
                    var hashGuardado = Convert.FromBase64String(lector.GetString(0));
                    var salt = Convert.FromBase64String(lector.GetString(1));
                    string rolEncontrado = lector.GetString(2);
                    if (!CompararHash(password, salt, hashGuardado)) return ResultadoValidacionLogin.ContrasenaIncorrecta;
                    rol = rolEncontrado;
                    return ResultadoValidacionLogin.Correcto;
                }
            }
        }

        private static void AgregarParametrosCuenta(SqlCommand comando, string usuario, byte[] salt, byte[] hash)
        {
            comando.Parameters.Add("@usuario", SqlDbType.NVarChar, 80).Value = usuario;
            comando.Parameters.Add("@hash", SqlDbType.NVarChar, 128).Value = Convert.ToBase64String(hash);
            comando.Parameters.Add("@salt", SqlDbType.NVarChar, 128).Value = Convert.ToBase64String(salt);
        }

        private static void CrearHash(string password, out byte[] salt, out byte[] hash)
        {
            salt = new byte[16];
            using (var generador = RandomNumberGenerator.Create())
                generador.GetBytes(salt);

            using (var derivador = new Rfc2898DeriveBytes(password, salt, IteracionesHash, HashAlgorithmName.SHA256))
                hash = derivador.GetBytes(32);
        }

        private static bool CompararHash(string password, byte[] salt, byte[] hashGuardado)
        {
            byte[] hashCalculado;
            using (var derivador = new Rfc2898DeriveBytes(password, salt, IteracionesHash, HashAlgorithmName.SHA256))
                hashCalculado = derivador.GetBytes(hashGuardado.Length);

            if (hashCalculado.Length != hashGuardado.Length) return false;
            int diferencia = 0;
            for (int i = 0; i < hashCalculado.Length; i++) diferencia |= hashCalculado[i] ^ hashGuardado[i];
            return diferencia == 0;
        }
    }
}
