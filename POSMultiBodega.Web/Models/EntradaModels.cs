using System.ComponentModel.DataAnnotations;

namespace POSMultiBodega.Web.Models
{
    public class LoginModel
    {
        [Required, EmailAddress]
        public string Correo { get; set; }

        [Required, DataType(DataType.Password)]
        public string Clave { get; set; }
    }

    public class UsuarioNuevoModel
    {
        [Required, StringLength(120)]
        public string Nombre { get; set; }

        [Required, EmailAddress, StringLength(160)]
        public string Correo { get; set; }

        [Required, MinLength(10), DataType(DataType.Password)]
        public string Clave { get; set; }
        public string Rol { get; set; } = "Cajero";
    }
}
