using System;
using System.Linq;
using POSMultiBodega.DAL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.BLL
{
    public class VentaServicio
    {
        readonly OperacionRepositorio operaciones = new OperacionRepositorio();
        public int Registrar(PedidoVenta pedido, int usuario)
        {
            if (pedido == null || pedido.Items == null || pedido.Items.Count == 0 || pedido.Items.Count > 100)
                throw new ArgumentException("El carrito no es válido");
            return operaciones.Venta(pedido, usuario);
        }

        public int Transferir(PedidoTransferencia p, int usuario) => operaciones.Transferir(p, usuario);
        public void Ajustar(AjusteInventario p, int usuario) => operaciones.Ajustar(p, usuario);
    }
}
