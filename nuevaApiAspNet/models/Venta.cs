using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nuevaApiAspNet.models
{
    public class Venta
    {
        [Key]
        public int VentaId { get; set; }
        public DateTime fecha { get; set; }
        public double total { get; set; }
        public string documento { get; set; }
        [ForeignKey("documento")]
        public virtual Cliente cliente { get; set; }
        public double impuestoCalculado {  get; set; }
        public int idPago { get; set; }
        [ForeignKey("idPago")]
        public virtual Pago pago { get; set; }
    }
}
