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

        // Acciones elaboradas con apoyo de IA generativa (ChatGPT/OpenAI) y
        // adaptadas al flujo MVC y a las validaciones existentes del proyecto.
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
