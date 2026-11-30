using System.Web.Mvc;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
    // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
    // para aplicar roles a las acciones y convertir altas de usuario en solicitudes.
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

        // Registrar Préstamo / Venta (antes: venderLibro() en JavaScript)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Prestar(int id)
        {
            if (!BibliotecaRepositorio.Prestar(id))
                TempData["Error"] = "¡No quedan copias disponibles de este libro!";

            return RedirectToAction("Index");
        }
    }
}
