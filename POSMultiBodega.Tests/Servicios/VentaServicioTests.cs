using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using POSMultiBodega.BLL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Tests.Servicios
{
    [TestClass]
    public class VentaServicioTests
    {
        [TestMethod]
        public void RegistrarRechazaUnCarritoVacio()
        {
            Assert.ThrowsException<ArgumentException>(() => new VentaServicio().Registrar(new PedidoVenta(), 1));
        }

        [TestMethod]
        public void TransferirRechazaLaMismaBodegaComoOrigenYDestino()
        {
            var pedido = new PedidoTransferencia
            {
                OrigenBodegaId = 1,
                DestinoBodegaId = 1,
                ProductoId = 1,
                Cantidad = 2
            };
            Assert.ThrowsException<ArgumentException>(() => new VentaServicio().Transferir(pedido, 1));
        }
    }
}
