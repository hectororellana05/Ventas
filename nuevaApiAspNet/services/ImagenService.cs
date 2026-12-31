using nuevaApiAspNet.DTOs;

namespace nuevaApiAspNet.services
{
    public class ImagenService
    {
        private readonly IWebHostEnvironment _environment;
        public ImagenService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> guardarImagen(IFormFile imagen)
        {
            if (imagen.Length == 0 || imagen.Length > 5 * (1024 * 1024))
                throw new ArgumentException("La imagen debe pesar entre 1 byte y 5 MB.");
            var extensiones = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(imagen.FileName).ToLowerInvariant();
            if (!extensiones.Contains(extension))
            {
                throw new ArgumentException("extension invalida para subir");
            }
            var carpeta = Path.Combine(_environment.WebRootPath, "uploads", "productos");
            Directory.CreateDirectory(carpeta);
            var nombre = $"{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(carpeta, nombre);
            await using var stream = new FileStream(
                rutaCompleta,
                FileMode.CreateNew
            );
            await imagen.CopyToAsync(stream);
            return $"/uploads/productos/{nombre}";
        }

        public void EliminarImagen(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("la direccion url no puede ser nula");
            }
            var img = Path.GetFileName(url);
            var ruta = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "productos",
                img
            );
            if (File.Exists(ruta))
            {
                File.Delete(ruta);
            }
        }
    }
}
