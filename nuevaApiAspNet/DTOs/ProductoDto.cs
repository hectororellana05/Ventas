namespace nuevaApiAspNet.DTOs
{
    public class ProductoDto
    {
        public string? nombre { get; set; }
        public decimal precioUnitario { get; set; }
        public string? categoria { get; set; }
        public IFormFile? imagen { get; set; }
        public int cantidad { get; set; }
    }
}
