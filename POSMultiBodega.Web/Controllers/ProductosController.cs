using System;
using System.Linq;
using System.Web.Mvc;
using POSMultiBodega.DAL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Controllers
{
    public class ProductosController : BaseController
    {
        readonly CatalogoRepositorio repo = new CatalogoRepositorio();
        readonly OperacionRepositorio operaciones = new OperacionRepositorio();
        public ActionResult Index(string q = "")
        {
            ViewBag.Q = q;
            ViewBag.Existencias = repo.Inventarios().GroupBy(x => x.ProductoId).ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(x => (long)x.Cantidad));
            return View(repo.Productos(q));
        }

        [Authorize(Roles = "Administrador")]
        public ActionResult Editar(int id = 0)
        {
            var producto = id == 0 ? new Producto
            {
                StockMinimo = 5
            }

            : repo.Productos().FirstOrDefault(x => x.ProductoId == id);
            if (producto == null)
                return HttpNotFound();
            PrepararFormulario(producto);
            return View(producto);
        }

        [HttpPost, Authorize(Roles = "Administrador"), ValidateAntiForgeryToken]
        public ActionResult Editar(Producto m, int? bodegaInicial, int? cantidadInicial)
        {
            bool nuevo = m.ProductoId == 0;
            if (nuevo && (!bodegaInicial.HasValue || bodegaInicial.Value < 1))
                ModelState.AddModelError("BodegaInicial", "Selecciona la bodega.");
            if (nuevo && (!cantidadInicial.HasValue || cantidadInicial.Value < 0))
                ModelState.AddModelError("CantidadInicial", "Ingresa una cantidad inicial de cero o más.");
            if (ModelState.IsValid)
            {
                try
                {
                    if (nuevo)
                        operaciones.CrearProducto(m, bodegaInicial.Value, cantidadInicial.Value, UsuarioId);
                    else
                        repo.Guardar(m);
                    TempData["Exito"] = nuevo ? "Producto y existencias iniciales guardados" : "Producto guardado";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            PrepararFormulario(m, bodegaInicial);
            return View(m);
        }

        void PrepararFormulario(Producto producto, int? bodegaInicial = null)
        {
            ViewBag.Categorias = new SelectList(repo.Categorias().Where(x => x.Activo || x.CategoriaId == producto.CategoriaId), "CategoriaId", "Nombre", producto.CategoriaId);
            if (producto.ProductoId != 0)
                return;
            var bodegas = repo.Bodegas().Where(x => x.Activo).ToList();
            if (!bodegaInicial.HasValue && bodegas.Count == 1)
                bodegaInicial = bodegas[0].BodegaId;
            ViewBag.BodegasIniciales = new SelectList(bodegas, "BodegaId", "Nombre", bodegaInicial);
        }

        public JsonResult Buscar(string q = "")
        {
            var productos = repo.Productos(q).Where(x => x.Activo).Take(25).Select(x => new { id = x.ProductoId, nombre = x.Nombre, codigo = x.Codigo, precio = x.PrecioVenta });
            return Json(productos, JsonRequestBehavior.AllowGet);
        }
    }
}
