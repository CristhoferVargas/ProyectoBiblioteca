using System.Collections.Generic;
using System.Linq;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public enum ResultadoOperacionPrestamo
    {
        Registrado,
        PlazoInvalido,
        CarritoVacio,
        CantidadInvalida,
        LibroNoEncontrado,
        StockInsuficiente
    }

    public static class PrestamoServicio
    {
        public static List<PrestamoActualModel> ListarActuales() { return PrestamosRepositorio.ListarActuales(); }
        public static List<PrestamoActualModel> ListarHistorial(string usuario) { return PrestamosRepositorio.ListarHistorial(usuario); }
        public static bool Devolver(int id) { return PrestamosRepositorio.Devolver(id); }

        public static ResultadoOperacionPrestamo Registrar(RegistrarPrestamoModel model, string usuario)
        {
            if (model == null || !new[] { 1, 5, 7, 30 }.Contains(model.DuracionDias))
                return ResultadoOperacionPrestamo.PlazoInvalido;
            if (model.Libros == null || model.Libros.Count == 0)
                return ResultadoOperacionPrestamo.CarritoVacio;
            if (model.Libros.Any(linea => linea.LibroId < 1 || linea.Cantidad < 1))
                return ResultadoOperacionPrestamo.CantidadInvalida;

            var resultado = PrestamosRepositorio.Registrar(model.Libros, model.DuracionDias, usuario);
            switch (resultado)
            {
                case ResultadoRegistrarPrestamo.LibroNoEncontrado:
                    return ResultadoOperacionPrestamo.LibroNoEncontrado;
                case ResultadoRegistrarPrestamo.StockInsuficiente:
                    return ResultadoOperacionPrestamo.StockInsuficiente;
                default:
                    return ResultadoOperacionPrestamo.Registrado;
            }
        }
    }
}
