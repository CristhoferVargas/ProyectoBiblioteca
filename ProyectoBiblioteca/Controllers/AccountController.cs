using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Controllers
{
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.HayAdministrador = CuentasRepositorio.HayAdministrador();
            return View(new LoginModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.HayAdministrador = CuentasRepositorio.HayAdministrador();
            if (!ModelState.IsValid) return View(model);

            string rol;
            var resultado = CuentasRepositorio.ValidarCredenciales(model.Usuario.Trim(), model.Password, out rol);
            if (resultado == ResultadoValidacionLogin.UsuarioIncorrecto)
            {
                ModelState.AddModelError("Usuario", "El usuario o la cédula no está registrado.");
                return View(model);
            }
            if (resultado == ResultadoValidacionLogin.ContrasenaIncorrecta)
            {
                ModelState.AddModelError("Password", "La contraseña es incorrecta.");
                return View(model);
            }

            EmitirCookie(model.Usuario.Trim(), rol);
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Libros");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult InicializarAdmin()
        {
            if (CuentasRepositorio.HayAdministrador()) return RedirectToAction("Login");
            return View(new CrearAdminModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InicializarAdmin(CrearAdminModel model)
        {
            if (CuentasRepositorio.HayAdministrador()) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(model);

            if (!CuentasRepositorio.CrearAdministrador(model.Usuario.Trim(), model.Password))
                return RedirectToAction("Login");

            EmitirCookie(model.Usuario.Trim(), "Admin");
            TempData["Ok"] = "Administrador creado. Ya puede administrar la biblioteca.";
            return RedirectToAction("Index", "Libros");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult CrearCuenta()
        {
            if (!CuentasRepositorio.HayAdministrador()) return RedirectToAction("InicializarAdmin");
            return View(new CrearCuentaUsuarioModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearCuenta(CrearCuentaUsuarioModel model)
        {
            if (!CuentasRepositorio.HayAdministrador()) return RedirectToAction("InicializarAdmin");
            if (!ModelState.IsValid) return View(model);

            var resultado = CuentasRepositorio.CrearCuentaUsuario(model.Cedula, model.Password);
            if (resultado == ResultadoCrearCuentaUsuario.CedulaNoRegistrada)
            {
                ModelState.AddModelError("Cedula", "No encontramos esa cédula en el registro de usuarios. Revise el número o solicite al administrador que registre su perfil primero.");
                return View(model);
            }
            if (resultado == ResultadoCrearCuentaUsuario.CuentaExistente)
            {
                ModelState.AddModelError("Cedula", "Esta cédula ya tiene una cuenta. Inicie sesión con ella o contacte al administrador si no recuerda la contraseña.");
                return View(model);
            }

            EmitirCookie(CuentasRepositorio.NormalizarCedula(model.Cedula), "Usuario");
            TempData["Ok"] = "Cuenta creada correctamente.";
            return RedirectToAction("Index", "Libros");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        private void EmitirCookie(string usuario, string rol)
        {
            var ticket = new FormsAuthenticationTicket(
                1,
                usuario,
                DateTime.Now,
                DateTime.Now.AddMinutes(60),
                false,
                rol,
                FormsAuthentication.FormsCookiePath);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                Path = FormsAuthentication.FormsCookiePath
            };

            Response.Cookies.Add(cookie);
        }
    }
}
