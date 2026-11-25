using System.Web.Mvc;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;
using System.Collections.Generic;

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
            CargarTiposUsuario();
            return View(new UsuarioModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(UsuarioModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarTiposUsuario(model.TipoUsuario);
                return View(model);
            }

            if (!BibliotecaRepositorio.AgregarUsuario(model))
            {
                ModelState.AddModelError("Cedula", "Ya existe un usuario con esa cédula.");
                CargarTiposUsuario(model.TipoUsuario);
                return View(model);
            }

            TempData["Ok"] = "¡Usuario registrado con éxito!";
            return RedirectToAction("Index");
        }

        // Acciones elaboradas con apoyo de IA generativa (ChatGPT/OpenAI) y
        // adaptadas al flujo MVC y a las validaciones actuales del proyecto.
        [HttpGet]
        public ActionResult Editar(int id)
        {
            var usuario = BibliotecaRepositorio.ObtenerUsuario(id);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario que desea editar.";
                return RedirectToAction("Index");
            }

            CargarTiposUsuario(usuario.TipoUsuario);
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(UsuarioModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarTiposUsuario(model.TipoUsuario);
                return View(model);
            }

            if (!BibliotecaRepositorio.ActualizarUsuario(model))
            {
                if (BibliotecaRepositorio.ObtenerUsuario(model.Id) == null)
                {
                    TempData["Error"] = "No se encontró el usuario que desea actualizar.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("Cedula", "Ya existe otro usuario con esa cédula.");
                CargarTiposUsuario(model.TipoUsuario);
                return View(model);
            }

            TempData["Ok"] = "Usuario actualizado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            if (!BibliotecaRepositorio.EliminarUsuario(id))
                TempData["Error"] = "No se encontró el usuario que desea eliminar.";
            else
                TempData["Ok"] = "Usuario eliminado correctamente.";

            return RedirectToAction("Index");
        }

        private void CargarTiposUsuario(string seleccionado = null)
        {
            ViewBag.TiposUsuario = new SelectList(
                new List<string> { "Estudiante", "Profesor" }, seleccionado);
        }
    }
}
