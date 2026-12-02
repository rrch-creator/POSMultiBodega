using System;
using System.Linq;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class BodegasController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        public ActionResult Index() => View(repo.Bodegas());
        [Authorize(Roles = "Administrador")]
        public ActionResult Editar(int id = 0) => View(id == 0 ? new Bodega() : repo.Bodegas().FirstOrDefault(x => x.BodegaId == id));
        [HttpPost, Authorize(Roles = "Administrador"), ValidateAntiForgeryToken]
        public ActionResult Editar(Bodega m)
        {
            if (!ModelState.IsValid)
                return View(m);
            try
            {
                repo.Guardar(m);
                TempData["Exito"] = "Bodega guardada";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(m);
            }
        }
    }
}
