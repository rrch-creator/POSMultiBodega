using System;
using System.Web.Mvc;

namespace POSMultiBodega.Web.Controllers
{
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected int UsuarioId
        {
            get
            {
                int id;
                return int.TryParse(User.Identity.Name.Split('|')[0], out id) ? id : 0;
            }
        }

        protected bool EsAdministrador => User.IsInRole("Administrador");

        protected ActionResult ErrorOperacion(Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index");
        }
    }
}
