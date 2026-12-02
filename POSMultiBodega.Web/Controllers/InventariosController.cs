using System;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.BLL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class InventariosController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        public ActionResult Index(int bodega = 0)
        {
            ViewBag.Bodegas = new SelectList(repo.Bodegas(), "BodegaId", "Nombre");
            return View(repo.Inventarios(bodega));
        }

        [Authorize(Roles = "Administrador")]
        public ActionResult Ajustar()
        {
            ViewBag.Bodegas = new SelectList(repo.Bodegas(), "BodegaId", "Nombre");
            ViewBag.Productos = new SelectList(repo.Productos(), "ProductoId", "Nombre");
            return View(new AjusteInventario { Tipo = "Entrada" });
        }

        [HttpPost, Authorize(Roles = "Administrador"), ValidateAntiForgeryToken]
        public ActionResult Ajustar(AjusteInventario m)
        {
            try
            {
                new VentaServicio().Ajustar(m, UsuarioId);
                TempData["Exito"] = "Movimiento registrado";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Bodegas = new SelectList(repo.Bodegas(), "BodegaId", "Nombre");
                ViewBag.Productos = new SelectList(repo.Productos(), "ProductoId", "Nombre");
                return View(m);
            }
        }

        public ActionResult Movimientos() => View(repo.Movimientos());
    }
}
