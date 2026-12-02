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
        public static List<PrestamoActualModel> ListarActuales(string buscar, string buscarPor)
        {
            var prestamos = PrestamosRepositorio.ListarActuales();
            if (string.IsNullOrWhiteSpace(buscar)) return prestamos;

            string termino = buscar.Trim();
            switch ((buscarPor ?? "todos").ToLowerInvariant())
            {
                case "libro": return prestamos.Where(prestamo => Coincide(prestamo.TituloLibro, termino)).ToList();
                case "autor": return prestamos.Where(prestamo => Coincide(prestamo.Autor, termino)).ToList();
                case "usuario": return prestamos.Where(prestamo => Coincide(prestamo.Usuario, termino)).ToList();
                default: return prestamos.Where(prestamo =>
                    Coincide(prestamo.TituloLibro, termino) || Coincide(prestamo.Autor, termino) ||
                    Coincide(prestamo.Usuario, termino)).ToList();
            }
        }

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

        private static bool Coincide(string valor, string termino)
        {
            return !string.IsNullOrEmpty(valor) && valor.IndexOf(termino, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
