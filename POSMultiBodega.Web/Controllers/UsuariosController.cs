using System;
using System.Web.Mvc;
using POSMultiBodega.BLL;
using POSMultiBodega.Web.Models;

namespace POSMultiBodega.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : BaseController
    {
        readonly SeguridadServicio servicio = new SeguridadServicio();
        public ActionResult Index() => View(servicio.Usuarios());
        public ActionResult Nuevo() => View(new UsuarioNuevoModel());
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Nuevo(UsuarioNuevoModel m)
        {
            if (!ModelState.IsValid)
                return View(m);
            try
            {
                servicio.Registrar(m.Nombre, m.Correo, m.Clave, m.Rol);
                TempData["Exito"] = "Usuario registrado";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(m);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Estado(int id, bool activo)
        {
            if (id == UsuarioId)
            {
                TempData["Error"] = "No puedes desactivar tu propia cuenta";
                return RedirectToAction("Index");
            }

            servicio.CambiarEstado(id, activo);
            return RedirectToAction("Index");
        }
    }
}
