using System.Web.Mvc;
using POSMultiBodega.DAL;

namespace POSMultiBodega.Web.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            return View(new CatalogoRepositorio().Dashboard());
        }
    }
}
