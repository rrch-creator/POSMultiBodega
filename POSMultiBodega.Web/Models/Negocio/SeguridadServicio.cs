using System;
using System.Security.Cryptography;
using POSMultiBodega.DAL;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.BLL
{
    public class SeguridadServicio
    {
        readonly SeguridadRepositorio repo = new SeguridadRepositorio();
        public bool HayUsuarios() => repo.HayUsuarios();
        public void Instalar(string nombre, string correo, string clave)
        {
            Validar(nombre, correo, clave);
            repo.CrearPrimero(nombre.Trim(), correo.Trim().ToLowerInvariant(), Hash(clave));
        }

        public void Registrar(string nombre, string correo, string clave, string rol)
        {
            Validar(nombre, correo, clave);
            if (rol != "Administrador" && rol != "Cajero")
                throw new ArgumentException("Rol inválido");
            repo.Crear(nombre.Trim(), correo.Trim().ToLowerInvariant(), Hash(clave), rol);
        }

        static void Validar(string nombre, string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 120 || string.IsNullOrWhiteSpace(correo) || correo.Length > 160 || !correo.Contains("@") || string.IsNullOrEmpty(clave) || clave.Length < 10)
                throw new ArgumentException("Nombre, correo o contraseña inválidos (mínimo 10 caracteres)");
        }

        public Usuario Ingresar(string correo, string clave)
        {
            var par = repo.Buscar((correo ?? "").Trim().ToLowerInvariant());
            return par != null && par.Item1.Activo && Verificar(clave, par.Item2) ? par.Item1 : null;
        }

        public System.Collections.Generic.List<Usuario> Usuarios() => repo.Listar();
        public void CambiarEstado(int id, bool activo) => repo.CambiarEstado(id, activo);
        static string Hash(string clave)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var salt = new byte[16];
                rng.GetBytes(salt);
                using (var pbk = new Rfc2898DeriveBytes(clave, salt, 150000, HashAlgorithmName.SHA256))
                    return "PBKDF2-SHA256$150000$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(pbk.GetBytes(32));
            }
        }

        static bool Verificar(string clave, string valor)
        {
            try
            {
                var a = valor.Split('$');
                if (a.Length != 4 || a[0] != "PBKDF2-SHA256")
                    return false;
                int n = int.Parse(a[1]);
                if (n < 100000 || n > 1000000)
                    return false;
                var salt = Convert.FromBase64String(a[2]);
                var esperado = Convert.FromBase64String(a[3]);
                using (var pbk = new Rfc2898DeriveBytes(clave ?? "", salt, n, HashAlgorithmName.SHA256))
                {
                    var generado = pbk.GetBytes(esperado.Length);
                    int diferencia = 0;
                    for (int i = 0; i < esperado.Length; i++)
                        diferencia |= esperado[i] ^ generado[i];
                    return diferencia == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
