using System;
using System.Linq;
using System.Text.RegularExpressions;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public enum ResultadoGuardarLibro
    {
        Agregado,
        SolicitudEnviada,
        CantidadInvalida
    }

    public static class LibroServicio
    {
        public static CatalogoLibrosModel Listar(string buscar, string autor, string categoria, string orden)
        {
            var popularidad = PrestamosRepositorio.ContarPrestamosPorLibro();
            var todos = BibliotecaRepositorio.ListarLibros();
            var consulta = todos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim();
                consulta = consulta.Where(libro =>
                    Contiene(libro.Titulo, termino) || Contiene(libro.Autor, termino) ||
                    Contiene(libro.ISBN, termino) || Contiene(NormalizarIsbn(libro.ISBN), NormalizarIsbn(termino)) ||
                    Contiene(libro.Categoria, termino));
            }
            if (!string.IsNullOrWhiteSpace(autor))
                consulta = consulta.Where(libro => string.Equals(libro.Autor, autor, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(categoria))
                consulta = consulta.Where(libro => string.Equals(libro.Categoria, categoria, StringComparison.OrdinalIgnoreCase));

            var elementos = consulta.Select(libro =>
            {
                int cantidadPrestamos;
                popularidad.TryGetValue(libro.Id, out cantidadPrestamos);
                return new LibroCatalogoItemModel { Libro = libro, VecesPrestado = cantidadPrestamos };
            });

            string ordenSeleccionado = orden == "disponibilidad" || orden == "popularidad" ? orden : "titulo";
            if (ordenSeleccionado == "disponibilidad")
                elementos = elementos.OrderByDescending(item => item.Libro.Stock).ThenBy(item => item.Libro.Titulo);
            else if (ordenSeleccionado == "popularidad")
                elementos = elementos.OrderByDescending(item => item.VecesPrestado).ThenBy(item => item.Libro.Titulo);
            else
                elementos = elementos.OrderBy(item => item.Libro.Titulo);

            return new CatalogoLibrosModel
            {
                Libros = elementos.ToList(),
                Autores = todos.Select(libro => libro.Autor).Where(valor => !string.IsNullOrWhiteSpace(valor)).Distinct().OrderBy(valor => valor).ToList(),
                Categorias = todos.Select(libro => libro.Categoria).Where(valor => !string.IsNullOrWhiteSpace(valor)).Distinct().OrderBy(valor => valor).ToList(),
                Buscar = buscar,
                Autor = autor,
                Categoria = categoria,
                Orden = ordenSeleccionado
            };
        }

        public static ResultadoGuardarLibro Guardar(LibroModel libro, bool esAdministrador, string solicitante)
        {
            if (!esAdministrador && libro.Stock < 1) return ResultadoGuardarLibro.CantidadInvalida;

            if (!esAdministrador)
            {
                SolicitudesRepositorio.Agregar(new SolicitudModel
                {
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    ISBN = libro.ISBN,
                    Categoria = libro.Categoria,
                    StockSolicitado = libro.Stock,
                    Solicitante = solicitante
                });
                return ResultadoGuardarLibro.SolicitudEnviada;
            }

            BibliotecaRepositorio.AgregarLibro(libro);
            return ResultadoGuardarLibro.Agregado;
        }

        public static LibroModel Obtener(int id) { return BibliotecaRepositorio.ObtenerLibro(id); }
        public static bool Actualizar(LibroModel libro) { return BibliotecaRepositorio.ActualizarLibro(libro); }
        public static bool Eliminar(int id) { return BibliotecaRepositorio.EliminarLibro(id); }

        public static System.Collections.Generic.List<LibroDisponiblePrestamoModel> ListarDisponiblesParaPrestamo()
        {
            return BibliotecaRepositorio.ListarLibros()
                .Where(libro => libro.Stock > 0)
                .Select(libro => new LibroDisponiblePrestamoModel
                {
                    Id = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Stock = libro.Stock
                }).ToList();
        }

        private static bool Contiene(string texto, string termino)
        {
            return !string.IsNullOrEmpty(texto) && texto.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string NormalizarIsbn(string isbn)
        {
            return Regex.Replace(isbn ?? "", @"[\s-]", "");
        }
    }
}
