using System.Web.Mvc;
using ProyectoBiblioteca.Negocio;
using ProyectoBiblioteca.Models;
using System.Collections.Generic;

namespace ProyectoBiblioteca.Controllers
{
    // Acceso exclusivo para administrador, incluso si se solicita una ruta directa.
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        // Ver Usuarios
        public ActionResult Index(string buscar, string buscarPor)
        {
            string campoSeleccionado = buscarPor ?? "todos";
            ViewBag.Buscar = buscar;
            ViewBag.BuscarPor = campoSeleccionado;
            ViewBag.CamposBusqueda = CamposBusquedaUsuario(campoSeleccionado);
            return View(UsuarioServicio.Listar(buscar, campoSeleccionado));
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

            if (!UsuarioServicio.Agregar(model))
            {
                ModelState.AddModelError("Cedula", "Ya existe un usuario con esa cédula.");
                CargarTiposUsuario(model.TipoUsuario);
                return View(model);
            }

            TempData["Ok"] = "¡Usuario registrado con éxito!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Editar(int id)
        {
            var usuario = UsuarioServicio.Obtener(id);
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

            if (!UsuarioServicio.Actualizar(model))
            {
                if (UsuarioServicio.Obtener(model.Id) == null)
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
            if (!UsuarioServicio.Eliminar(id))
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

        private static IEnumerable<SelectListItem> CamposBusquedaUsuario(string seleccionado)
        {
            return new[]
            {
                new SelectListItem { Text = "Todos los campos", Value = "todos", Selected = seleccionado == "todos" },
                new SelectListItem { Text = "Nombre", Value = "nombre", Selected = seleccionado == "nombre" },
                new SelectListItem { Text = "Cédula", Value = "cedula", Selected = seleccionado == "cedula" },
                new SelectListItem { Text = "Correo", Value = "correo", Selected = seleccionado == "correo" },
                new SelectListItem { Text = "Tipo de usuario", Value = "tipo", Selected = seleccionado == "tipo" },
                new SelectListItem { Text = "Estado", Value = "estado", Selected = seleccionado == "estado" }
            };
        }
    }
}
