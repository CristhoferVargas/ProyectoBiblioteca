using System.Web.Mvc;
using System.Collections.Generic;
using ProyectoBiblioteca.Negocio;

namespace ProyectoBiblioteca.Controllers
{
    [Authorize]
    public class PrestamosController : Controller
    {
        [Authorize(Roles = "Admin")]
        public ActionResult Index(string buscar, string buscarPor)
        {
            string campoSeleccionado = buscarPor ?? "todos";
            ViewBag.Buscar = buscar;
            ViewBag.BuscarPor = campoSeleccionado;
            ViewBag.CamposBusqueda = CamposBusquedaPrestamo(campoSeleccionado);
            return View(PrestamoServicio.ListarActuales(buscar, campoSeleccionado));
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

        private static IEnumerable<SelectListItem> CamposBusquedaPrestamo(string seleccionado)
        {
            return new[]
            {
                new SelectListItem { Text = "Todos los campos", Value = "todos", Selected = seleccionado == "todos" },
                new SelectListItem { Text = "Libro", Value = "libro", Selected = seleccionado == "libro" },
                new SelectListItem { Text = "Autor", Value = "autor", Selected = seleccionado == "autor" },
                new SelectListItem { Text = "Usuario", Value = "usuario", Selected = seleccionado == "usuario" }
            };
        }
    }
}
