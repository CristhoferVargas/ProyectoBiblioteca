using System.Collections.Generic;
using System.Linq;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    // Acceso a datos con Entity Framework y SQL Server LocalDB.
    public static class BibliotecaRepositorio
    {
        // ---------- LIBROS ----------
        public static List<LibroModel> ListarLibros()
        {
            using (var db = new BibliotecaContext())
                return db.Libros.OrderBy(l => l.Titulo).ToList();
        }

        public static void AgregarLibro(LibroModel libro)
        {
            using (var db = new BibliotecaContext())
            {
                db.Libros.Add(libro);
                db.SaveChanges();
            }
        }
        public static LibroModel ObtenerLibro(int id)
        {
            using (var db = new BibliotecaContext())
            {
                return db.Libros.FirstOrDefault(l => l.Id == id);
            }
        }

        public static bool ActualizarLibro(LibroModel libroActualizado)
        {
            using (var db = new BibliotecaContext())
            {
                var libro = db.Libros.FirstOrDefault(l => l.Id == libroActualizado.Id);
                if (libro == null) return false;

                libro.Titulo = libroActualizado.Titulo;
                libro.Autor = libroActualizado.Autor;
                libro.Stock = libroActualizado.Stock;
                db.SaveChanges();
                return true;
            }
        }

        public static bool EliminarLibro(int id)
        {
            using (var db = new BibliotecaContext())
            {
                var libro = db.Libros.FirstOrDefault(l => l.Id == id);
                if (libro == null) return false;

                db.Libros.Remove(libro);
                db.SaveChanges();
                return true;
            }
        }

        // Resta una copia. Devuelve false si el libro no existe o ya no quedan copias.
        public static bool Prestar(int id)
        {
            using (var db = new BibliotecaContext())
            {
                var libro = db.Libros.FirstOrDefault(l => l.Id == id);
                if (libro == null || libro.Stock <= 0) return false;
                libro.Stock--;
                db.SaveChanges();
                return true;
            }
        }

        // ---------- USUARIOS ----------
        public static List<UsuarioModel> ListarUsuarios()
        {
            using (var db = new BibliotecaContext())
                return db.Usuarios.OrderBy(u => u.Nombre).ToList();
        }

        public static bool AgregarUsuario(UsuarioModel usuario)
        {
            using (var db = new BibliotecaContext())
            {
                // Normaliza la cédula para que espacios pegados en el formulario no impidan crear la cuenta.
                usuario.Cedula = CuentasRepositorio.NormalizarCedula(usuario.Cedula);
                bool existe = db.Usuarios.Any(u => u.Cedula == usuario.Cedula);
                if (existe) return false;

                usuario.Estado = "Nuevo Usuario";
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return true;
            }
        }

        // Busca usando el mismo DbSet y mapeo que alimenta la pantalla Ver Usuarios.
        public static bool ExisteCedulaRegistrada(string cedula)
        {
            string cedulaNormalizada = CuentasRepositorio.NormalizarCedula(cedula);
            using (var db = new BibliotecaContext())
            {
                return db.Usuarios
                    .Select(u => u.Cedula)
                    .ToList()
                    .Any(c => CuentasRepositorio.NormalizarCedula(c) == cedulaNormalizada);
            }
        }

        public static UsuarioModel ObtenerUsuario(int id)
        {
            using (var db = new BibliotecaContext())
            {
                return db.Usuarios.FirstOrDefault(u => u.Id == id);
            }
        }

        // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
        // para mantener sincronizada la cuenta al editar o eliminar un perfil.
        public static bool ActualizarUsuario(UsuarioModel usuarioActualizado)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var db = new BibliotecaContext())
            using (var transaccion = db.Database.BeginTransaction())
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.Id == usuarioActualizado.Id);
                if (usuario == null) return false;

                bool cedulaDuplicada = db.Usuarios.Any(u => u.Id != usuarioActualizado.Id && u.Cedula == usuarioActualizado.Cedula);
                if (cedulaDuplicada) return false;

                bool cuentaDuplicada = db.Database.SqlQuery<int>(@"SELECT COUNT(1) FROM dbo.CuentasAcceso
WHERE Cedula = @p0 AND Cedula <> @p1;", usuarioActualizado.Cedula, usuario.Cedula).Single() > 0;
                if (cuentaDuplicada) return false;

                db.Database.ExecuteSqlCommand(@"UPDATE dbo.CuentasAcceso
SET Usuario = @p0, Cedula = @p0 WHERE Cedula = @p1 AND Rol = N'Usuario';",
                    usuarioActualizado.Cedula, usuario.Cedula);

                usuario.Nombre = usuarioActualizado.Nombre;
                usuario.Cedula = usuarioActualizado.Cedula;
                usuario.Correo = usuarioActualizado.Correo;
                usuario.TipoUsuario = usuarioActualizado.TipoUsuario;
                db.SaveChanges();
                transaccion.Commit();
                return true;
            }
        }

        public static bool EliminarUsuario(int id)
        {
            EsquemaSeguridad.AsegurarTablas();
            using (var db = new BibliotecaContext())
            using (var transaccion = db.Database.BeginTransaction())
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario == null) return false;

                db.Database.ExecuteSqlCommand("DELETE FROM dbo.CuentasAcceso WHERE Cedula = @p0 AND Rol = N'Usuario';", usuario.Cedula);
                db.Usuarios.Remove(usuario);
                db.SaveChanges();
                transaccion.Commit();
                return true;
            }
        }
    }
}
