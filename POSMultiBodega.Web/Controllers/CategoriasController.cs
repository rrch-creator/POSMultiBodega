using System;
using System.Linq;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class CategoriasController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        public ActionResult Index() => View(repo.Categorias());
        [Authorize(Roles = "Administrador")]
        public ActionResult Editar(int id = 0) => View(id == 0 ? new Categoria() : repo.Categorias().FirstOrDefault(x => x.CategoriaId == id));
        [HttpPost, Authorize(Roles = "Administrador"), ValidateAntiForgeryToken]
        public ActionResult Editar(Categoria m)
        {
            if (!ModelState.IsValid)
                return View(m);
            try
            {
                repo.Guardar(m);
                TempData["Exito"] = "Categoría guardada";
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
