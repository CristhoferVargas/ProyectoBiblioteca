using System.Collections.Generic;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public static class UsuarioServicio
    {
        public static List<UsuarioModel> Listar() { return BibliotecaRepositorio.ListarUsuarios(); }
        public static bool Agregar(UsuarioModel usuario) { return BibliotecaRepositorio.AgregarUsuario(usuario); }
        public static UsuarioModel Obtener(int id) { return BibliotecaRepositorio.ObtenerUsuario(id); }
        public static bool Actualizar(UsuarioModel usuario) { return BibliotecaRepositorio.ActualizarUsuario(usuario); }
        public static bool Eliminar(int id) { return BibliotecaRepositorio.EliminarUsuario(id); }
    }
}
