using System.ComponentModel.DataAnnotations.Schema;

namespace nuevaApiAspNet.models
{
    public class detalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        [ForeignKey("VentaId")]
        public virtual Venta venta { get; set; }
        public int productoId { get; set; }
        [ForeignKey("productoId")]
        public virtual Producto producto { get; set; }
        public int cantidad { get; set; }
    }
}
