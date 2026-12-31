using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace nuevaApiAspNet.models
{
    public class ProductoAtributo
    {
        public int Id { get; set; }
        public int idProducto { get; set; }
        [ForeignKey("idProducto")]
        [JsonIgnore]
        public virtual Producto producto { get; set; }
        public int idValor { get; set; }
        [ForeignKey("idValor")]
        [JsonIgnore]
        public virtual Valor valor { get; set; }
    }
}
