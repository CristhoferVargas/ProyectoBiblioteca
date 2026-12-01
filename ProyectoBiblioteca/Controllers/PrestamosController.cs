using System.Web.Mvc;
using ProyectoBiblioteca.Data;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PrestamosController : Controller
    {
        public ActionResult Index()
        {
            return View(PrestamosRepositorio.ListarActuales());
        }

        [HttpPost]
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
