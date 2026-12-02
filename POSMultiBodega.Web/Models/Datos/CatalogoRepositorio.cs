using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.DAL
{
    public class CatalogoRepositorio
    {
        static string S(DataRow r, string c) => r[c] == DBNull.Value ? "" : Convert.ToString(r[c]);
        public List<Bodega> Bodegas()
        {
            var l = new List<Bodega>();
            foreach (DataRow r in Conexion.Tabla("SELECT * FROM Bodegas ORDER BY Nombre").Rows)
                l.Add(new Bodega { BodegaId = (int)r["BodegaId"], Nombre = S(r, "Nombre"), Direccion = S(r, "Direccion"), Telefono = S(r, "Telefono"), Activo = (bool)r["Activo"] });
            return l;
        }

        public void Guardar(Bodega x)
        {
            if (x.BodegaId == 0)
                Conexion.Ejecutar("INSERT Bodegas(Nombre,Direccion,Telefono,Activo) VALUES(@n,@d,@t,@a)", Conexion.P("@n", x.Nombre), Conexion.P("@d", x.Direccion), Conexion.P("@t", x.Telefono), Conexion.P("@a", x.Activo));
            else
                Conexion.Ejecutar("UPDATE Bodegas SET Nombre=@n,Direccion=@d,Telefono=@t,Activo=@a WHERE BodegaId=@id", Conexion.P("@n", x.Nombre), Conexion.P("@d", x.Direccion), Conexion.P("@t", x.Telefono), Conexion.P("@a", x.Activo), Conexion.P("@id", x.BodegaId));
        }

        public List<Categoria> Categorias()
        {
            var l = new List<Categoria>();
            foreach (DataRow r in Conexion.Tabla("SELECT * FROM Categorias ORDER BY Nombre").Rows)
                l.Add(new Categoria { CategoriaId = (int)r["CategoriaId"], Nombre = S(r, "Nombre"), Descripcion = S(r, "Descripcion"), Activo = (bool)r["Activo"] });
            return l;
        }

        public void Guardar(Categoria x)
        {
            if (x.CategoriaId == 0)
                Conexion.Ejecutar("INSERT Categorias(Nombre,Descripcion,Activo) VALUES(@n,@d,@a)", Conexion.P("@n", x.Nombre), Conexion.P("@d", x.Descripcion), Conexion.P("@a", x.Activo));
            else
                Conexion.Ejecutar("UPDATE Categorias SET Nombre=@n,Descripcion=@d,Activo=@a WHERE CategoriaId=@id", Conexion.P("@n", x.Nombre), Conexion.P("@d", x.Descripcion), Conexion.P("@a", x.Activo), Conexion.P("@id", x.CategoriaId));
        }

        public List<Producto> Productos(string texto = "")
        {
            var l = new List<Producto>();
            foreach (DataRow r in Conexion.Tabla("SELECT * FROM Productos WHERE (@q='' OR Nombre LIKE '%'+@q+'%' OR Codigo LIKE '%'+@q+'%') ORDER BY Nombre", Conexion.P("@q", texto ?? "")).Rows)
                l.Add(new Producto { ProductoId = (int)r["ProductoId"], Codigo = S(r, "Codigo"), Nombre = S(r, "Nombre"), Descripcion = S(r, "Descripcion"), PrecioCompra = (decimal)r["PrecioCompra"], PrecioVenta = (decimal)r["PrecioVenta"], StockMinimo = (int)r["StockMinimo"], CategoriaId = (int)r["CategoriaId"], ImagenRuta = S(r, "ImagenRuta"), Activo = (bool)r["Activo"] });
            return l;
        }

        const string InsertarProductoSql = @"INSERT Productos(Codigo,Nombre,Descripcion,PrecioCompra,PrecioVenta,StockMinimo,CategoriaId,ImagenRuta,Activo)
   OUTPUT INSERTED.ProductoId VALUES(@c,@n,@d,@pc,@pv,@sm,@cat,@img,@a)";
        internal static int InsertarProducto(SqlConnection conexion, SqlTransaction transaccion, Producto producto)
        {
            using (var comando = new SqlCommand(InsertarProductoSql, conexion, transaccion))
            {
                comando.Parameters.AddRange(Pars(producto));
                return (int)comando.ExecuteScalar();
            }
        }

        public void Guardar(Producto x)
        {
            if (x.ProductoId == 0)
                Conexion.Escalar(InsertarProductoSql, Pars(x));
            else
                Conexion.Ejecutar(@"UPDATE Productos SET Codigo=@c,Nombre=@n,Descripcion=@d,PrecioCompra=@pc,PrecioVenta=@pv,StockMinimo=@sm,CategoriaId=@cat,ImagenRuta=@img,Activo=@a WHERE ProductoId=@id", Pars(x, true));
        }

        static System.Data.SqlClient.SqlParameter[] Pars(Producto x, bool id = false)
        {
            var p = new List<System.Data.SqlClient.SqlParameter>
            {
                Conexion.P("@c", x.Codigo),
                Conexion.P("@n", x.Nombre),
                Conexion.P("@d", x.Descripcion),
                Conexion.P("@pc", x.PrecioCompra),
                Conexion.P("@pv", x.PrecioVenta),
                Conexion.P("@sm", x.StockMinimo),
                Conexion.P("@cat", x.CategoriaId),
                Conexion.P("@img", x.ImagenRuta),
                Conexion.P("@a", x.Activo)
            };
            if (id)
                p.Add(Conexion.P("@id", x.ProductoId));
            return p.ToArray();
        }

        public List<Inventario> Inventarios(int bodega = 0)
        {
            var l = new List<Inventario>();
            foreach (DataRow r in Conexion.Tabla(@"SELECT i.*,p.Nombre Producto,b.Nombre Bodega FROM Inventarios i JOIN Productos p ON p.ProductoId=i.ProductoId JOIN Bodegas b ON b.BodegaId=i.BodegaId WHERE (@b=0 OR i.BodegaId=@b) ORDER BY b.Nombre,p.Nombre", Conexion.P("@b", bodega)).Rows)
                l.Add(new Inventario { InventarioId = (int)r["InventarioId"], ProductoId = (int)r["ProductoId"], BodegaId = (int)r["BodegaId"], Cantidad = (int)r["Cantidad"], FechaActualizacion = (DateTime)r["FechaActualizacion"], Producto = S(r, "Producto"), Bodega = S(r, "Bodega") });
            return l;
        }

        public List<Movimiento> Movimientos()
        {
            var l = new List<Movimiento>();
            foreach (DataRow r in Conexion.Tabla(@"SELECT TOP 150 m.*,p.Nombre Producto,b.Nombre Bodega FROM MovimientosInventario m JOIN Productos p ON p.ProductoId=m.ProductoId JOIN Bodegas b ON b.BodegaId=m.BodegaId ORDER BY m.Fecha DESC").Rows)
                l.Add(new Movimiento { Fecha = (DateTime)r["Fecha"], Producto = S(r, "Producto"), Bodega = S(r, "Bodega"), Tipo = S(r, "Tipo"), Cantidad = (int)r["Cantidad"], Referencia = S(r, "Referencia") });
            return l;
        }

        public List<Venta> Ventas()
        {
            var l = new List<Venta>();
            foreach (DataRow r in Conexion.Tabla(@"SELECT TOP 200 v.*,b.Nombre Bodega FROM Ventas v JOIN Bodegas b ON b.BodegaId=v.BodegaId ORDER BY v.VentaId DESC").Rows)
                l.Add(new Venta { VentaId = (int)r["VentaId"], Fecha = (DateTime)r["Fecha"], BodegaId = (int)r["BodegaId"], Bodega = S(r, "Bodega"), UsuarioId = (int)r["UsuarioId"], MedioPago = S(r, "MedioPago"), Total = (decimal)r["Total"] });
            return l;
        }

        public VentaConsulta Venta(int id)
        {
            var v = Ventas().Find(x => x.VentaId == id);
            if (v == null)
                return null;
            var l = new List<VentaDetalle>();
            foreach (DataRow r in Conexion.Tabla(@"SELECT d.*,p.Nombre Producto FROM DetalleVentas d JOIN Productos p ON p.ProductoId=d.ProductoId WHERE d.VentaId=@id", Conexion.P("@id", id)).Rows)
                l.Add(new VentaDetalle { ProductoId = (int)r["ProductoId"], Producto = S(r, "Producto"), Cantidad = (int)r["Cantidad"], PrecioUnitario = (decimal)r["PrecioUnitario"], Subtotal = (decimal)r["Subtotal"] });
            return new VentaConsulta
            {
                Venta = v,
                Lineas = l
            };
        }

        public List<Transferencia> Transferencias()
        {
            var l = new List<Transferencia>();
            foreach (DataRow r in Conexion.Tabla(@"SELECT TOP 150 t.*,o.Nombre Origen,d.Nombre Destino,(SELECT SUM(Cantidad) FROM DetalleTransferencias WHERE TransferenciaId=t.TransferenciaId) Cantidad FROM Transferencias t JOIN Bodegas o ON o.BodegaId=t.OrigenBodegaId JOIN Bodegas d ON d.BodegaId=t.DestinoBodegaId ORDER BY t.TransferenciaId DESC").Rows)
                l.Add(new Transferencia { TransferenciaId = (int)r["TransferenciaId"], Fecha = (DateTime)r["Fecha"], Origen = S(r, "Origen"), Destino = S(r, "Destino"), Estado = S(r, "Estado"), Cantidad = Convert.ToInt32(r["Cantidad"]) });
            return l;
        }

        public Dashboard Dashboard()
        {
            return new Dashboard
            {
                Bodegas = Convert.ToInt32(Conexion.Escalar("SELECT COUNT(*) FROM Bodegas WHERE Activo=1")),
                Productos = Convert.ToInt32(Conexion.Escalar("SELECT COUNT(*) FROM Productos WHERE Activo=1")),
                VentasHoy = Convert.ToDecimal(Conexion.Escalar("SELECT COALESCE(SUM(Total),0) FROM Ventas WHERE CONVERT(date,Fecha)=CONVERT(date,GETUTCDATE())")),
                BajoStock = Convert.ToInt32(Conexion.Escalar("SELECT COUNT(*) FROM Inventarios i JOIN Productos p ON i.ProductoId=p.ProductoId WHERE i.Cantidad<=p.StockMinimo"))
            };
        }
    }
}
