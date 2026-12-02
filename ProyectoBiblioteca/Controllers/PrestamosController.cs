using System.Web.Mvc;
using ProyectoBiblioteca.Data;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize]
    public class PrestamosController : Controller
    {
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            return View(PrestamosRepositorio.ListarActuales());
        }

        public ActionResult MiHistorial()
        {
            return View(PrestamosRepositorio.ListarHistorial(User.Identity.Name));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult Devolver(int id)
        {
            if (PrestamosRepositorio.Devolver(id))
                TempData["Ok"] = "Devolución registrada y disponibilidad actualizada.";
            else
                TempData["Error"] = "El préstamo ya fue devuelto o no existe.";

            return RedirectToAction("Index");
        }
    }
}
