namespace nuevaApiAspNet.models
{
    public class Pago
    {
        public int Id { get; set; }
        public string tipoPago { get; set; } = "";
        public string estado { get; set; } = "";
        public DateTime fechaProgramada { get; set; }
    }
}
