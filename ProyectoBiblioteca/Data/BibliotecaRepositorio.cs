using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    // Datos en memoria (se reinician al reiniciar la aplicación).
    // Más adelante se puede reemplazar por SQL Server sin tocar los controladores.
    public static class BibliotecaRepositorio
    {
        private static readonly object _candado = new object();

        private static readonly List<LibroModel> _libros = new List<LibroModel>
        {
            new LibroModel { Id = 1, Titulo = "El Principito",    Autor = "Antoine de Saint-Exupéry", Stock = 5 },
            new LibroModel { Id = 2, Titulo = "Cuentos Mágicos",  Autor = "Sanrio Team",              Stock = 3 }
        };

        private static readonly List<UsuarioModel> _usuarios = new List<UsuarioModel>
        {
            new UsuarioModel { Id = 1, Cedula = "101110111", Nombre = "María Gómez",  Correo = "maria@mail.com",  TipoUsuario = "Estudiante", Estado = "Nuevo Usuario" },
            new UsuarioModel { Id = 2, Cedula = "202220222", Nombre = "Carlos Pérez", Correo = "carlos@mail.com", TipoUsuario = "Profesor", Estado = "Regular" }
        };

        // ---------- LIBROS ----------
        public static List<LibroModel> ListarLibros()
        {
            lock (_candado) { return _libros.ToList(); }
        }

        public static void AgregarLibro(LibroModel libro)
        {
            lock (_candado)
            {
                libro.Id = _libros.Count == 0 ? 1 : _libros.Max(l => l.Id) + 1;
                _libros.Add(libro);
            }
        }

        // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
        // al repositorio en memoria y al modelo LibroModel existente.
        public static LibroModel ObtenerLibro(int id)
        {
            lock (_candado)
            {
                var libro = _libros.FirstOrDefault(l => l.Id == id);
                if (libro == null) return null;

                return new LibroModel
                {
                    Id = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Stock = libro.Stock
                };
            }
        }

        public static bool ActualizarLibro(LibroModel libroActualizado)
        {
            lock (_candado)
            {
                var libro = _libros.FirstOrDefault(l => l.Id == libroActualizado.Id);
                if (libro == null) return false;

                libro.Titulo = libroActualizado.Titulo;
                libro.Autor = libroActualizado.Autor;
                libro.Stock = libroActualizado.Stock;
                return true;
            }
        }

        public static bool EliminarLibro(int id)
        {
            lock (_candado)
            {
                var libro = _libros.FirstOrDefault(l => l.Id == id);
                if (libro == null) return false;

                _libros.Remove(libro);
                return true;
            }
        }

        // Resta una copia. Devuelve false si el libro no existe o ya no quedan copias.
        public static bool Prestar(int id)
        {
            lock (_candado)
            {
                var libro = _libros.FirstOrDefault(l => l.Id == id);
                if (libro == null || libro.Stock <= 0) return false;
                libro.Stock--;
                return true;
            }
        }

        // ---------- USUARIOS ----------
        public static List<UsuarioModel> ListarUsuarios()
        {
            lock (_candado) { return _usuarios.ToList(); }
        }

        // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
        // al modelo de usuario solicitado y al repositorio en memoria existente.
        // Devuelve false si ya existe un usuario con esa cédula.
        public static bool AgregarUsuario(UsuarioModel usuario)
        {
            lock (_candado)
            {
                bool existe = _usuarios.Any(u => string.Equals(u.Cedula, usuario.Cedula, StringComparison.OrdinalIgnoreCase));
                if (existe) return false;

                usuario.Id = _usuarios.Count == 0 ? 1 : _usuarios.Max(u => u.Id) + 1;
                usuario.Estado = "Nuevo Usuario";
                _usuarios.Add(usuario);
                return true;
            }
        }

        public static UsuarioModel ObtenerUsuario(int id)
        {
            lock (_candado)
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario == null) return null;

                return new UsuarioModel
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Cedula = usuario.Cedula,
                    Correo = usuario.Correo,
                    TipoUsuario = usuario.TipoUsuario,
                    Estado = usuario.Estado
                };
            }
        }

        public static bool ActualizarUsuario(UsuarioModel usuarioActualizado)
        {
            lock (_candado)
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == usuarioActualizado.Id);
                if (usuario == null) return false;

                bool cedulaDuplicada = _usuarios.Any(u => u.Id != usuarioActualizado.Id &&
                    string.Equals(u.Cedula, usuarioActualizado.Cedula, StringComparison.OrdinalIgnoreCase));
                if (cedulaDuplicada) return false;

                usuario.Nombre = usuarioActualizado.Nombre;
                usuario.Cedula = usuarioActualizado.Cedula;
                usuario.Correo = usuarioActualizado.Correo;
                usuario.TipoUsuario = usuarioActualizado.TipoUsuario;
                return true;
            }
        }

        public static bool EliminarUsuario(int id)
        {
            lock (_candado)
            {
                var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario == null) return false;

                _usuarios.Remove(usuario);
                return true;
            }
        }
    }
}
