using System;
using System.Data;
using System.Collections.Generic;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.DAL
{
    public class SeguridadRepositorio
    {
        public bool HayUsuarios() => Convert.ToInt32(Conexion.Escalar("SELECT COUNT(*) FROM Usuarios")) > 0;
        public void CrearPrimero(string nombre, string correo, string hash)
        {
            using (var cn = Conexion.Abrir())
            using (var tx = cn.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                using (var c = new System.Data.SqlClient.SqlCommand(@"IF EXISTS(SELECT 1 FROM Usuarios WITH(UPDLOCK,HOLDLOCK)) THROW 50001,'Ya existe administrador',1;
       INSERT Usuarios(Nombre,Correo,ClaveHash,RolId,Activo) VALUES(@n,@c,@h,(SELECT RolId FROM Roles WHERE Nombre='Administrador'),1)", cn, tx))
                {
                    c.Parameters.AddRange(new[] { Conexion.P("@n", nombre), Conexion.P("@c", correo), Conexion.P("@h", hash) });
                    c.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }

        public Tuple<Usuario, string> Buscar(string correo)
        {
            var t = Conexion.Tabla(@"SELECT u.UsuarioId,u.Nombre,u.Correo,u.ClaveHash,u.Activo,r.Nombre Rol FROM Usuarios u JOIN Roles r ON r.RolId=u.RolId WHERE u.Correo=@c", Conexion.P("@c", correo));
            if (t.Rows.Count == 0)
                return null;
            var x = t.Rows[0];
            return Tuple.Create(new Usuario { UsuarioId = (int)x["UsuarioId"], Nombre = (string)x["Nombre"], Correo = (string)x["Correo"], Rol = (string)x["Rol"], Activo = (bool)x["Activo"] }, (string)x["ClaveHash"]);
        }

        public List<Usuario> Listar()
        {
            var l = new List<Usuario>();
            foreach (DataRow x in Conexion.Tabla(@"SELECT u.UsuarioId,u.Nombre,u.Correo,u.Activo,r.Nombre Rol FROM Usuarios u JOIN Roles r ON r.RolId=u.RolId ORDER BY u.Nombre").Rows)
                l.Add(new Usuario { UsuarioId = (int)x["UsuarioId"], Nombre = (string)x["Nombre"], Correo = (string)x["Correo"], Rol = (string)x["Rol"], Activo = (bool)x["Activo"] });
            return l;
        }

        public void Crear(string nombre, string correo, string hash, string rol)
        {
            Conexion.Ejecutar("INSERT Usuarios(Nombre,Correo,ClaveHash,RolId,Activo) VALUES(@n,@c,@h,(SELECT RolId FROM Roles WHERE Nombre=@r),1)", Conexion.P("@n", nombre), Conexion.P("@c", correo), Conexion.P("@h", hash), Conexion.P("@r", rol));
        }

        public void CambiarEstado(int id, bool activo) => Conexion.Ejecutar("UPDATE Usuarios SET Activo=@a WHERE UsuarioId=@id", Conexion.P("@id", id), Conexion.P("@a", activo));
    }
}
