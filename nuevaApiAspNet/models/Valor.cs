using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace nuevaApiAspNet.models
{
    public class Valor
    {
        public int Id { get; set; }
        public string valorAtributo { get; set; }
        public int idAtributo { get; set; }
        [ForeignKey("idAtributo")]
        [JsonIgnore]
        public virtual Atributo Atributo { get; set; }
    }
}
