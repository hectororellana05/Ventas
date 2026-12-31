using System.ComponentModel.DataAnnotations;

namespace nuevaApiAspNet.models
{
    public class usuario
    {
        [Key]
        public int usuarioId { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Rol { get; set; } = "Usuario";
    }
}
