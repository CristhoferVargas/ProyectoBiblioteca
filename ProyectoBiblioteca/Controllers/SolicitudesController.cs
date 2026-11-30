using System.Web.Mvc;
using ProyectoBiblioteca.Data;

namespace ProyectoBiblioteca.Controllers
{
    // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
    // al flujo de aprobación de solicitudes solicitado.
    [Authorize(Roles = "Admin")]
    public class SolicitudesController : Controller
    {
        public ActionResult Index()
        {
            return View(SolicitudesRepositorio.Listar());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Aceptar(int id)
        {
            if (SolicitudesRepositorio.Aceptar(id))
                TempData["Ok"] = "Solicitud aceptada y libro agregado al inventario.";
            else
                TempData["Error"] = "La solicitud ya fue atendida o no existe.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Rechazar(int id)
        {
            if (SolicitudesRepositorio.Rechazar(id))
                TempData["Ok"] = "Solicitud rechazada.";
            else
                TempData["Error"] = "La solicitud ya fue atendida o no existe.";

            return RedirectToAction("Index");
        }
    }
}
