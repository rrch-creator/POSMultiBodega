using System;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.BLL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class VentasController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        public ActionResult Index() => View(repo.Ventas());
        public ActionResult Pos()
        {
            ViewBag.Bodegas = new SelectList(repo.Bodegas(), "BodegaId", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public JsonResult Registrar(PedidoVenta pedido)
        {
            try
            {
                var id = new VentaServicio().Registrar(pedido, UsuarioId);
                return Json(new { ok = true, id = id });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400;
                return Json(new { ok = false, error = ex.Message });
            }
        }

        public ActionResult Detalle(int id)
        {
            var v = repo.Venta(id);
            if (v == null)
                return HttpNotFound();
            return View(v);
        }

        public ActionResult Ticket(int id)
        {
            var v = repo.Venta(id);
            if (v == null)
                return HttpNotFound();
            return File(POSMultiBodega.Web.Servicios.PdfTicket.Crear(v), "application/pdf", "Ticket-" + id + ".pdf");
        }
    }
}
