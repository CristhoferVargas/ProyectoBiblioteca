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

        // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
        // al contexto Entity Framework y al modelo LibroModel existente.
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

        // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
        // al contexto Entity Framework y al modelo de usuario solicitado.
        // Devuelve false si ya existe un usuario con esa cédula.
        public static bool AgregarUsuario(UsuarioModel usuario)
        {
            using (var db = new BibliotecaContext())
            {
                bool existe = db.Usuarios.Any(u => u.Cedula == usuario.Cedula);
                if (existe) return false;

                usuario.Estado = "Nuevo Usuario";
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return true;
            }
        }

        public static UsuarioModel ObtenerUsuario(int id)
        {
            using (var db = new BibliotecaContext())
            {
                return db.Usuarios.FirstOrDefault(u => u.Id == id);
            }
        }

        public static bool ActualizarUsuario(UsuarioModel usuarioActualizado)
        {
            using (var db = new BibliotecaContext())
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.Id == usuarioActualizado.Id);
                if (usuario == null) return false;

                bool cedulaDuplicada = db.Usuarios.Any(u => u.Id != usuarioActualizado.Id && u.Cedula == usuarioActualizado.Cedula);
                if (cedulaDuplicada) return false;

                usuario.Nombre = usuarioActualizado.Nombre;
                usuario.Cedula = usuarioActualizado.Cedula;
                usuario.Correo = usuarioActualizado.Correo;
                usuario.TipoUsuario = usuarioActualizado.TipoUsuario;
                db.SaveChanges();
                return true;
            }
        }

        public static bool EliminarUsuario(int id)
        {
            using (var db = new BibliotecaContext())
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario == null) return false;

                db.Usuarios.Remove(usuario);
                db.SaveChanges();
                return true;
            }
        }
    }
}
