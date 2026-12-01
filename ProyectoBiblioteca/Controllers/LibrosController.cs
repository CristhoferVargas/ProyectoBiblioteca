using System.Web.Mvc;
using System.Linq;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize]
    public class LibrosController : Controller
    {
        // Inventario y Stock
        public ActionResult Index(string buscar, string autor, string categoria, string orden)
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
                consulta = consulta.Where(libro => string.Equals(libro.Autor, autor, System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(categoria))
                consulta = consulta.Where(libro => string.Equals(libro.Categoria, categoria, System.StringComparison.OrdinalIgnoreCase));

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

            return View(new CatalogoLibrosModel
            {
                Libros = elementos.ToList(),
                Autores = todos.Select(libro => libro.Autor).Where(valor => !string.IsNullOrWhiteSpace(valor)).Distinct().OrderBy(valor => valor).ToList(),
                Categorias = todos.Select(libro => libro.Categoria).Where(valor => !string.IsNullOrWhiteSpace(valor)).Distinct().OrderBy(valor => valor).ToList(),
                Buscar = buscar,
                Autor = autor,
                Categoria = categoria,
                Orden = ordenSeleccionado
            });
        }

        // Agregar Libro
        [HttpGet]
        public ActionResult Crear()
        {
            ViewBag.EsAdmin = User.IsInRole("Admin");
            return View(new LibroModel { Stock = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(LibroModel model)
        {
            ViewBag.EsAdmin = User.IsInRole("Admin");
            if (!User.IsInRole("Admin") && model.Stock < 1)
                ModelState.AddModelError("Stock", "La solicitud debe ser de al menos una copia.");
            if (!ModelState.IsValid) return View(model);

            if (!User.IsInRole("Admin"))
            {
                SolicitudesRepositorio.Agregar(new SolicitudModel
                {
                    Titulo = model.Titulo,
                    Autor = model.Autor,
                    ISBN = model.ISBN,
                    Categoria = model.Categoria,
                    StockSolicitado = model.Stock,
                    Solicitante = User.Identity.Name
                });
                TempData["Ok"] = "Solicitud enviada al administrador para su revisión.";
                return RedirectToAction("Index");
            }

            BibliotecaRepositorio.AgregarLibro(model);
            TempData["Ok"] = "¡Libro agregado al inventario con éxito!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult Editar(int id)
        {
            var libro = BibliotecaRepositorio.ObtenerLibro(id);
            if (libro == null)
            {
                TempData["Error"] = "No se encontró el libro que desea editar.";
                return RedirectToAction("Index");
            }

            return View(libro);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(LibroModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!BibliotecaRepositorio.ActualizarLibro(model))
            {
                TempData["Error"] = "No se encontró el libro que desea actualizar.";
                return RedirectToAction("Index");
            }

            TempData["Ok"] = "Libro actualizado correctamente.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            if (!BibliotecaRepositorio.EliminarLibro(id))
                TempData["Error"] = "No se encontró el libro que desea eliminar.";
            else
                TempData["Ok"] = "Libro eliminado correctamente.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult RegistrarPrestamo(int? id)
        {
            var model = new RegistrarPrestamoModel
            {
                Libros = id.HasValue
                    ? new System.Collections.Generic.List<ItemCarritoPrestamoModel> { new ItemCarritoPrestamoModel { LibroId = id.Value, Cantidad = 1 } }
                    : new System.Collections.Generic.List<ItemCarritoPrestamoModel>(),
                DuracionDias = 1
            };
            CargarLibrosDisponibles(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarPrestamo(RegistrarPrestamoModel model)
        {
            if (!new[] { 1, 5, 7, 30 }.Contains(model.DuracionDias))
                ModelState.AddModelError("DuracionDias", "Seleccione uno de los plazos disponibles.");
            if (model.Libros == null || model.Libros.Count == 0)
                ModelState.AddModelError("Libros", "Agregue al menos un libro al carrito.");
            else if (model.Libros.Any(linea => linea.LibroId < 1 || linea.Cantidad < 1))
                ModelState.AddModelError("Libros", "Revise los libros y las cantidades del carrito.");

            if (!ModelState.IsValid)
            {
                if (model.Libros == null) model.Libros = new System.Collections.Generic.List<ItemCarritoPrestamoModel>();
                CargarLibrosDisponibles(model);
                return View(model);
            }

            var resultado = PrestamosRepositorio.Registrar(model.Libros, model.DuracionDias, User.Identity.Name);
            if (resultado == ResultadoRegistrarPrestamo.LibroNoEncontrado)
                TempData["Error"] = "No se encontró el libro seleccionado.";
            else if (resultado == ResultadoRegistrarPrestamo.StockInsuficiente)
                TempData["Error"] = "La cantidad solicitada supera las copias disponibles.";
            else
                TempData["Ok"] = "Carrito de préstamos registrado. Se guardaron las fechas y horas y se actualizó la disponibilidad.";

            return RedirectToAction("Index");
        }

        private static void CargarLibrosDisponibles(RegistrarPrestamoModel model)
        {
            model.LibrosDisponibles = BibliotecaRepositorio.ListarLibros()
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
            return !string.IsNullOrEmpty(texto) && texto.IndexOf(termino, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string NormalizarIsbn(string isbn)
        {
            return System.Text.RegularExpressions.Regex.Replace(isbn ?? "", @"[\s-]", "");
        }
    }
}
