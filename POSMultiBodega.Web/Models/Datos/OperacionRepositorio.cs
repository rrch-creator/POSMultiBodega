using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.DAL
{
    public class OperacionRepositorio
    {
        static SqlCommand Cmd(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] p)
        {
            var c = new SqlCommand(sql, cn, tx);
            c.Parameters.AddRange(p);
            return c;
        }

        static int Stock(SqlConnection cn, SqlTransaction tx, int producto, int bodega)
        {
            using (var c = Cmd(cn, tx, "SELECT Cantidad FROM Inventarios WITH(UPDLOCK,HOLDLOCK) WHERE ProductoId=@p AND BodegaId=@b", Conexion.P("@p", producto), Conexion.P("@b", bodega)))
            {
                var n = c.ExecuteScalar();
                return n == null ? 0 : (int)n;
            }
        }

        static void Cambiar(SqlConnection cn, SqlTransaction tx, int producto, int bodega, int cantidad)
        {
            using (var c = Cmd(cn, tx, @"IF EXISTS(SELECT 1 FROM Inventarios WHERE ProductoId=@p AND BodegaId=@b)
 UPDATE Inventarios SET Cantidad=Cantidad+@q,FechaActualizacion=SYSUTCDATETIME() WHERE ProductoId=@p AND BodegaId=@b
 ELSE INSERT Inventarios(ProductoId,BodegaId,Cantidad,FechaActualizacion) VALUES(@p,@b,@q,SYSUTCDATETIME())", Conexion.P("@p", producto), Conexion.P("@b", bodega), Conexion.P("@q", cantidad)))
                c.ExecuteNonQuery();
        }

        static void Mover(SqlConnection cn, SqlTransaction tx, int producto, int bodega, int usuario, string tipo, int cantidad, string referencia)
        {
            using (var c = Cmd(cn, tx, "INSERT MovimientosInventario(ProductoId,BodegaId,UsuarioId,Tipo,Cantidad,Referencia) VALUES(@p,@b,@u,@t,@q,@r)", Conexion.P("@p", producto), Conexion.P("@b", bodega), Conexion.P("@u", usuario), Conexion.P("@t", tipo), Conexion.P("@q", cantidad), Conexion.P("@r", referencia)))
                c.ExecuteNonQuery();
        }

        public void CrearProducto(Producto producto, int bodega, int cantidad, int usuario)
        {
            if (producto == null || producto.ProductoId != 0 || bodega < 1 || cantidad < 0)
                throw new ArgumentException("Producto o inventario inicial inválido");
            using (var conexion = Conexion.Abrir())
            using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var comando = Cmd(conexion, transaccion, "SELECT 1 FROM Bodegas WHERE BodegaId=@b AND Activo=1", Conexion.P("@b", bodega)))
                {
                    if (comando.ExecuteScalar() == null)
                        throw new InvalidOperationException("Selecciona una bodega activa.");
                }

                int productoId = CatalogoRepositorio.InsertarProducto(conexion, transaccion, producto);
                Cambiar(conexion, transaccion, productoId, bodega, cantidad);
                if (cantidad > 0)
                    Mover(conexion, transaccion, productoId, bodega, usuario, "Entrada", cantidad, "Inventario inicial");
                transaccion.Commit();
            }
        }

        public int Venta(PedidoVenta pedido, int usuario)
        {
            if (pedido == null || pedido.BodegaId < 1 || pedido.Items == null || pedido.Items.Count == 0)
                throw new ArgumentException("Venta sin productos o bodega");
            var items = pedido.Items.GroupBy(x => x.ProductoId).Select(g => new ItemPedido { ProductoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) }).OrderBy(x => x.ProductoId).ToList();
            if (items.Any(x => x.ProductoId <= 0 || x.Cantidad <= 0 || x.Cantidad > 100000))
                throw new ArgumentException("Cantidades incorrectas");
            if (!new[]
            {
                "Efectivo",
                "Tarjeta",
                "Yape",
                "Plin"
            }.Contains(pedido.MedioPago))
                throw new ArgumentException("Medio de pago no válido");
            using (var cn = Conexion.Abrir())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    var precios = new Dictionary<int, decimal>();
                    decimal total = 0;
                    foreach (var item in items)
                    {
                        using (var c = Cmd(cn, tx, "SELECT PrecioVenta FROM Productos WITH(HOLDLOCK) WHERE ProductoId=@p AND Activo=1", Conexion.P("@p", item.ProductoId)))
                        {
                            var v = c.ExecuteScalar();
                            if (v == null)
                                throw new InvalidOperationException("Producto no disponible");
                            precios[item.ProductoId] = (decimal)v;
                        }

                        if (Stock(cn, tx, item.ProductoId, pedido.BodegaId) < item.Cantidad)
                            throw new InvalidOperationException("Stock insuficiente para producto " + item.ProductoId);
                        total += precios[item.ProductoId] * item.Cantidad;
                    }

                    int id;
                    using (var c = Cmd(cn, tx, @"INSERT Ventas(BodegaId,UsuarioId,Total,MedioPago) OUTPUT INSERTED.VentaId VALUES(@b,@u,@t,@m)", Conexion.P("@b", pedido.BodegaId), Conexion.P("@u", usuario), Conexion.P("@t", total), Conexion.P("@m", pedido.MedioPago)))
                        id = (int)c.ExecuteScalar();
                    foreach (var item in items)
                    {
                        var pu = precios[item.ProductoId];
                        using (var c = Cmd(cn, tx, @"INSERT DetalleVentas(VentaId,ProductoId,Cantidad,PrecioUnitario,Subtotal) VALUES(@v,@p,@q,@pu,@st)", Conexion.P("@v", id), Conexion.P("@p", item.ProductoId), Conexion.P("@q", item.Cantidad), Conexion.P("@pu", pu), Conexion.P("@st", pu * item.Cantidad)))
                            c.ExecuteNonQuery();
                        Cambiar(cn, tx, item.ProductoId, pedido.BodegaId, -item.Cantidad);
                        Mover(cn, tx, item.ProductoId, pedido.BodegaId, usuario, "Venta", item.Cantidad, "VENTA-" + id);
                    }

                    using (var c = Cmd(cn, tx, "INSERT Comprobantes(VentaId,Numero) VALUES(@id,@id)", Conexion.P("@id", id)))
                        c.ExecuteNonQuery();
                    tx.Commit();
                    return id;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public int Transferir(PedidoTransferencia p, int usuario)
        {
            if (p == null || p.OrigenBodegaId < 1 || p.DestinoBodegaId < 1 || p.OrigenBodegaId == p.DestinoBodegaId || p.ProductoId < 1 || p.Cantidad < 1)
                throw new ArgumentException("Transferencia inválida");
            using (var cn = Conexion.Abrir())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    // Tomar bloqueos en orden estable entre bodegas para reducir interbloqueos.
                    foreach (var b in new[]
                    {
                        p.OrigenBodegaId,
                        p.DestinoBodegaId
                    }.OrderBy(x => x))
                        Stock(cn, tx, p.ProductoId, b);
                    if (Stock(cn, tx, p.ProductoId, p.OrigenBodegaId) < p.Cantidad)
                        throw new InvalidOperationException("Stock insuficiente en origen");
                    int id;
                    using (var c = Cmd(cn, tx, "INSERT Transferencias(OrigenBodegaId,DestinoBodegaId,UsuarioId) OUTPUT INSERTED.TransferenciaId VALUES(@o,@d,@u)", Conexion.P("@o", p.OrigenBodegaId), Conexion.P("@d", p.DestinoBodegaId), Conexion.P("@u", usuario)))
                        id = (int)c.ExecuteScalar();
                    using (var c = Cmd(cn, tx, "INSERT DetalleTransferencias(TransferenciaId,ProductoId,Cantidad) VALUES(@t,@p,@q)", Conexion.P("@t", id), Conexion.P("@p", p.ProductoId), Conexion.P("@q", p.Cantidad)))
                        c.ExecuteNonQuery();
                    Cambiar(cn, tx, p.ProductoId, p.OrigenBodegaId, -p.Cantidad);
                    Cambiar(cn, tx, p.ProductoId, p.DestinoBodegaId, p.Cantidad);
                    Mover(cn, tx, p.ProductoId, p.OrigenBodegaId, usuario, "SalidaTransferencia", p.Cantidad, "TR-" + id);
                    Mover(cn, tx, p.ProductoId, p.DestinoBodegaId, usuario, "EntradaTransferencia", p.Cantidad, "TR-" + id);
                    tx.Commit();
                    return id;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public void Ajustar(AjusteInventario p, int usuario)
        {
            if (p == null || p.BodegaId < 1 || p.ProductoId < 1 || p.Cantidad < 1 || !(p.Tipo == "Entrada" || p.Tipo == "Salida"))
                throw new ArgumentException("Movimiento inválido");
            using (var cn = Conexion.Abrir())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int actual = Stock(cn, tx, p.ProductoId, p.BodegaId);
                    int delta = p.Tipo == "Entrada" ? p.Cantidad : -p.Cantidad;
                    if (actual + delta < 0)
                        throw new InvalidOperationException("Stock insuficiente");
                    Cambiar(cn, tx, p.ProductoId, p.BodegaId, delta);
                    Mover(cn, tx, p.ProductoId, p.BodegaId, usuario, p.Tipo, p.Cantidad, p.Referencia);
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}
