using System.ComponentModel.DataAnnotations.Schema;

namespace nuevaApiAspNet.models
{
    public class Producto
    {
        public int Id { get; set; }
        public string nombre { get; set; } = "";
        public decimal precioUnitario { get; set; }

        public int categoriaId { get; set; }
        [ForeignKey("categoriaId")]
        public virtual Categoria categoria { get; set; }
        public string? imgUrl { get; set; }
        public int cantidad { get; set; }
    }
}
