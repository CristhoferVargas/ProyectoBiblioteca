using System.Web.Mvc;
using ProyectoBiblioteca.Negocio;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize]
    public class LibrosController : Controller
    {
        // Inventario y Stock
        public ActionResult Index(string buscar, string autor, string categoria, string orden)
        {
            return View(LibroServicio.Listar(buscar, autor, categoria, orden));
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
            if (!ModelState.IsValid) return View(model);

            var resultado = LibroServicio.Guardar(model, User.IsInRole("Admin"), User.Identity.Name);
            if (resultado == ResultadoGuardarLibro.CantidadInvalida)
            {
                ModelState.AddModelError("Stock", "La solicitud debe ser de al menos una copia.");
                return View(model);
            }

            TempData["Ok"] = resultado == ResultadoGuardarLibro.SolicitudEnviada
                ? "Solicitud enviada al administrador para su revisión."
                : "¡Libro agregado al inventario con éxito!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult Editar(int id)
        {
            var libro = LibroServicio.Obtener(id);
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

            if (!LibroServicio.Actualizar(model))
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
            if (!LibroServicio.Eliminar(id))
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
            var resultado = PrestamoServicio.Registrar(model, User.Identity.Name);
            if (resultado == ResultadoOperacionPrestamo.PlazoInvalido)
                ModelState.AddModelError("DuracionDias", "Seleccione uno de los plazos disponibles.");
            else if (resultado == ResultadoOperacionPrestamo.CarritoVacio)
                ModelState.AddModelError("Libros", "Agregue al menos un libro al carrito.");
            else if (resultado == ResultadoOperacionPrestamo.CantidadInvalida)
                ModelState.AddModelError("Libros", "Revise los libros y las cantidades del carrito.");

            if (!ModelState.IsValid)
            {
                if (model.Libros == null) model.Libros = new System.Collections.Generic.List<ItemCarritoPrestamoModel>();
                CargarLibrosDisponibles(model);
                return View(model);
            }

            if (resultado == ResultadoOperacionPrestamo.LibroNoEncontrado)
                TempData["Error"] = "No se encontró el libro seleccionado.";
            else if (resultado == ResultadoOperacionPrestamo.StockInsuficiente)
                TempData["Error"] = "La cantidad solicitada supera las copias disponibles.";
            else
                TempData["Ok"] = "Carrito de préstamos registrado. Se guardaron las fechas y horas y se actualizó la disponibilidad.";

            return RedirectToAction("Index");
        }

        private static void CargarLibrosDisponibles(RegistrarPrestamoModel model)
        {
            model.LibrosDisponibles = LibroServicio.ListarDisponiblesParaPrestamo();
        }
    }
}
