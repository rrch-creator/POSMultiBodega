using System;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.BLL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class TransferenciasController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        public ActionResult Index() => View(repo.Transferencias());
        [Authorize(Roles = "Administrador")]
        public ActionResult Nueva()
        {
            Listas();
            return View(new PedidoTransferencia());
        }

        void Listas()
        {
            ViewBag.Bodegas = new SelectList(repo.Bodegas(), "BodegaId", "Nombre");
            ViewBag.Productos = new SelectList(repo.Productos(), "ProductoId", "Nombre");
        }

        [HttpPost, Authorize(Roles = "Administrador"), ValidateAntiForgeryToken]
        public ActionResult Nueva(PedidoTransferencia m)
        {
            try
            {
                var id = new VentaServicio().Transferir(m, UsuarioId);
                TempData["Exito"] = "Transferencia #" + id + " completada";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                Listas();
                return View(m);
            }
        }
    }
}
