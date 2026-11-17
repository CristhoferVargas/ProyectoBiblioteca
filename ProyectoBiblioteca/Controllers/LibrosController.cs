using System.Web.Mvc;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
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
            return View(new LibroModel { Stock = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(LibroModel model)
        {
            if (!ModelState.IsValid) return View(model);

            BibliotecaRepositorio.AgregarLibro(model);
            TempData["Ok"] = "¡Libro agregado al inventario con éxito!";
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
