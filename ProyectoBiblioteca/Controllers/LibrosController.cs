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
        public ActionResult Index()
        {
            return View(BibliotecaRepositorio.ListarLibros());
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
    }
}
