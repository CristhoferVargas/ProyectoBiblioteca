using System.Collections.Generic;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public static class SolicitudServicio
    {
        public static List<SolicitudModel> Listar() { return SolicitudesRepositorio.Listar(); }
        public static bool Aceptar(int id) { return SolicitudesRepositorio.Aceptar(id); }
        public static bool Rechazar(int id) { return SolicitudesRepositorio.Rechazar(id); }
    }
}
