using System.Web.Mvc;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
    public class UsuariosController : Controller
    {
        // Ver Usuarios
        public ActionResult Index()
        {
            return View(BibliotecaRepositorio.ListarUsuarios());
        }

        // Registrar Usuario
        [HttpGet]
        public ActionResult Crear()
        {
            return View(new UsuarioModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(UsuarioModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!BibliotecaRepositorio.AgregarUsuario(model))
            {
                ModelState.AddModelError("NumeroTarjeta", "Ya existe un usuario con ese número de tarjeta.");
                return View(model);
            }

            TempData["Ok"] = "¡Usuario registrado con éxito!";
            return RedirectToAction("Index");
        }
    }
}
