using System.Collections.Generic;
using System.Linq;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public static class UsuarioServicio
    {
        public static List<UsuarioModel> Listar(string buscar, string buscarPor)
        {
            var usuarios = BibliotecaRepositorio.ListarUsuarios();
            if (string.IsNullOrWhiteSpace(buscar)) return usuarios;

            string termino = buscar.Trim();
            switch ((buscarPor ?? "todos").ToLowerInvariant())
            {
                case "nombre": return usuarios.Where(usuario => Coincide(usuario.Nombre, termino)).ToList();
                case "cedula": return usuarios.Where(usuario => Coincide(usuario.Cedula, termino)).ToList();
                case "correo": return usuarios.Where(usuario => Coincide(usuario.Correo, termino)).ToList();
                case "tipo": return usuarios.Where(usuario => Coincide(usuario.TipoUsuario, termino)).ToList();
                case "estado": return usuarios.Where(usuario => Coincide(usuario.Estado, termino)).ToList();
                default: return usuarios.Where(usuario =>
                    Coincide(usuario.Nombre, termino) || Coincide(usuario.Cedula, termino) ||
                    Coincide(usuario.Correo, termino) || Coincide(usuario.TipoUsuario, termino) ||
                    Coincide(usuario.Estado, termino)).ToList();
            }
        }

        public static bool Agregar(UsuarioModel usuario) { return BibliotecaRepositorio.AgregarUsuario(usuario); }
        public static UsuarioModel Obtener(int id) { return BibliotecaRepositorio.ObtenerUsuario(id); }
        public static bool Actualizar(UsuarioModel usuario) { return BibliotecaRepositorio.ActualizarUsuario(usuario); }
        public static bool Eliminar(int id) { return BibliotecaRepositorio.EliminarUsuario(id); }

        private static bool Coincide(string valor, string termino)
        {
            return !string.IsNullOrEmpty(valor) && valor.IndexOf(termino, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
