using System.Web.Mvc;
using POSMultiBodega.DAL;

namespace POSMultiBodega.Web.Controllers
{
    public class ReportesController : BaseController
    {
        public ActionResult Index()
        {
            var r = new CatalogoRepositorio();
            ViewBag.Dashboard = r.Dashboard();
            return View(r.Ventas());
        }
    }
}
