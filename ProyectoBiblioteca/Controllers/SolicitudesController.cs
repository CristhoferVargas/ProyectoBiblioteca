using System.Web.Mvc;
using ProyectoBiblioteca.Negocio;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SolicitudesController : Controller
    {
        public ActionResult Index()
        {
            return View(SolicitudServicio.Listar());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Aceptar(int id)
        {
            if (SolicitudServicio.Aceptar(id))
                TempData["Ok"] = "Solicitud aceptada y libro agregado al inventario.";
            else
                TempData["Error"] = "La solicitud ya fue atendida o no existe.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Rechazar(int id)
        {
            if (SolicitudServicio.Rechazar(id))
                TempData["Ok"] = "Solicitud rechazada.";
            else
                TempData["Error"] = "La solicitud ya fue atendida o no existe.";

            return RedirectToAction("Index");
        }
    }
}
