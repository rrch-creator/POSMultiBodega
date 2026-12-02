using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using POSMultiBodega.BLL;
using POSMultiBodega.Web.Models;

namespace POSMultiBodega.Web.Controllers
{
    public class CuentaController : Controller
    {
        readonly SeguridadServicio servicio = new SeguridadServicio();
        [AllowAnonymous]
        public ActionResult Instalar()
        {
            if (servicio.HayUsuarios())
                return RedirectToAction("Login");
            return View(new UsuarioNuevoModel { Rol = "Administrador" });
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult Instalar(UsuarioNuevoModel m)
        {
            if (servicio.HayUsuarios())
                return RedirectToAction("Login");
            if (!ModelState.IsValid)
                return View(m);
            try
            {
                servicio.Instalar(m.Nombre, m.Correo, m.Clave);
                TempData["Exito"] = "Administrador creado. Inicia sesión.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(m);
            }
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            if (!servicio.HayUsuarios())
                return RedirectToAction("Instalar");
            return View(new LoginModel());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel m)
        {
            if (!ModelState.IsValid)
                return View(m);
            var u = servicio.Ingresar(m.Correo, m.Clave);
            if (u == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas o cuenta inactiva");
                return View(m);
            }

            var fecha = DateTime.Now;
            var ticket = new FormsAuthenticationTicket(1, u.UsuarioId + "|" + u.Correo, fecha, fecha.AddHours(8), false, u.Rol, FormsAuthentication.FormsCookiePath);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
            cookie.HttpOnly = true;
            cookie.Secure = Request.IsSecureConnection;
            cookie.SameSite = SameSiteMode.Lax;
            Response.Cookies.Add(cookie);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}
