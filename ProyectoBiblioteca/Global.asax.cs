using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Data.Entity;
using System.Security.Principal;
using System.Threading;
using System.Web.Security;
using ProyectoBiblioteca.Data;

namespace ProyectoBiblioteca
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // El esquema se actualiza con cambios SQL aditivos en EsquemaSeguridad.
            // Evita que EF rechace bases existentes cuando cambia el modelo y las recree.
            Database.SetInitializer<BibliotecaContext>(null);
            EsquemaSeguridad.AsegurarTablas();
        }

        protected void Application_AuthenticateRequest()
        {
            var cookie = Context.Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null || string.IsNullOrWhiteSpace(cookie.Value)) return;

            try
            {
                var ticket = FormsAuthentication.Decrypt(cookie.Value);
                if (ticket == null || ticket.Expired || string.IsNullOrWhiteSpace(ticket.UserData)) return;

                var identidad = new GenericIdentity(ticket.Name, "Forms");
                var principal = new GenericPrincipal(identidad, new[] { ticket.UserData });
                Context.User = principal;
                Thread.CurrentPrincipal = principal;
            }
            catch
            {
                FormsAuthentication.SignOut();
            }
        }
    }
}
