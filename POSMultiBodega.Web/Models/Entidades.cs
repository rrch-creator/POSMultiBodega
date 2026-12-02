using System;
using System.ComponentModel.DataAnnotations;

namespace POSMultiBodega.Entidades
{
    public class Bodega
    {
        public int BodegaId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(200)]
        public string Direccion { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Categoria
    {
        public int CategoriaId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Producto
    {
        public int ProductoId { get; set; }

        [Required, StringLength(50)]
        public string Codigo { get; set; }

        [Required, StringLength(150)]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        [Range(0, 100000000)]
        public decimal PrecioCompra { get; set; }

        [Range(0, 100000000)]
        public decimal PrecioVenta { get; set; }

        [Range(0, int.MaxValue)]
        public int StockMinimo { get; set; }
        public int CategoriaId { get; set; }
        public string ImagenRuta { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class Inventario
    {
        public int InventarioId { get; set; }
        public int ProductoId { get; set; }
        public int BodegaId { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public string Producto { get; set; }
        public string Bodega { get; set; }
    }

    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
    }

    public class Venta
    {
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; }
        public int BodegaId { get; set; }
        public string Bodega { get; set; }
        public decimal Total { get; set; }
        public string MedioPago { get; set; }
        public int UsuarioId { get; set; }
    }

    public class VentaDetalle
    {
        public int ProductoId { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class VentaConsulta
    {
        public Venta Venta { get; set; }
        public System.Collections.Generic.List<VentaDetalle> Lineas { get; set; }
    }

    public class Transferencia
    {
        public int TransferenciaId { get; set; }
        public DateTime Fecha { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Estado { get; set; }
        public int Cantidad { get; set; }
    }

    public class Movimiento
    {
        public DateTime Fecha { get; set; }
        public string Producto { get; set; }
        public string Bodega { get; set; }
        public string Tipo { get; set; }
        public int Cantidad { get; set; }
        public string Referencia { get; set; }
    }

    public class Dashboard
    {
        public int Productos { get; set; }
        public int Bodegas { get; set; }
        public decimal VentasHoy { get; set; }
        public int BajoStock { get; set; }
    }

    public class ItemPedido
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }

    public class PedidoVenta
    {
        public int BodegaId { get; set; }
        public string MedioPago { get; set; }
        public System.Collections.Generic.List<ItemPedido> Items { get; set; }
    }

    public class PedidoTransferencia
    {
        public int OrigenBodegaId { get; set; }
        public int DestinoBodegaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }

    public class AjusteInventario
    {
        public int BodegaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string Tipo { get; set; }
        public string Referencia { get; set; }
    }
}
