using Microsoft.VisualStudio.TestTools.UnitTesting;
using POSMultiBodega.Web.Controllers;
using POSMultiBodega.Web.Models;
using System.Web.Mvc;

namespace POSMultiBodega.Tests.Controllers
{
    [TestClass]
    public class CuentaControllerTests
    {
        [TestMethod]
        public void LoginConFormularioInvalidoVuelveAMostrarLosDatos()
        {
            var controller = new CuentaController();
            var model = new LoginModel();
            controller.ModelState.AddModelError("Correo", "El correo es obligatorio.");
            var result = controller.Login(model) as ViewResult;
            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.IsFalse(controller.ModelState.IsValid);
        }
    }
}
