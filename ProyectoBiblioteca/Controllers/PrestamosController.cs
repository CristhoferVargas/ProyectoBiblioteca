using System.Web.Mvc;
using ProyectoBiblioteca.Negocio;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize]
    public class PrestamosController : Controller
    {
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            return View(PrestamoServicio.ListarActuales());
        }

        public ActionResult MiHistorial()
        {
            return View(PrestamoServicio.ListarHistorial(User.Identity.Name));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult Devolver(int id)
        {
            if (PrestamoServicio.Devolver(id))
                TempData["Ok"] = "Devolución registrada y disponibilidad actualizada.";
            else
                TempData["Error"] = "El préstamo ya fue devuelto o no existe.";

            return RedirectToAction("Index");
        }
    }
}
