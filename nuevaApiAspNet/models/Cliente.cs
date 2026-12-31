using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace nuevaApiAspNet.models
{
    public class Cliente
    {
        [Key]
        public string documento { get; set; } = "";
        public string tipoDocumento { get; set; } = "";
        public string nombre { get; set; } = "";
        public string apellidos { get; set; } = "";
        public DateTime? fechaNacimiento { get; set;}
        public string sexo { get; set; } = "";
        public string correoElectronico { get;  set; } = "";
    }
}
