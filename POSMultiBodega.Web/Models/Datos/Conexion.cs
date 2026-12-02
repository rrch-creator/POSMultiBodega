using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace POSMultiBodega.DAL
{
    public static class Conexion
    {
        public static SqlConnection Abrir()
        {
            var cs = ConfigurationManager.ConnectionStrings["POSDB"];
            if (cs == null)
                throw new ConfigurationErrorsException("Falta ConnectionStrings POSDB en Web.config");
            var conn = new SqlConnection(cs.ConnectionString);
            conn.Open();
            return conn;
        }

        public static SqlParameter P(string nombre, object valor) => new SqlParameter(nombre, valor ?? DBNull.Value);
        public static DataTable Tabla(string sql, params SqlParameter[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parametros);
                var t = new DataTable();
                da.Fill(t);
                return t;
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Escalar(string sql, params SqlParameter[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteScalar();
            }
        }
    }
}
