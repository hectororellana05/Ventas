using FluentValidation;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public class ProductoService : IProductoService
    {
        private readonly GeneralContext _context;
        private readonly ImagenService _imagenService;
        private readonly ICategoriaService _categoriaService;
        public ProductoService(GeneralContext context, ImagenService imagenService, ICategoriaService categoriaService)
        {
            _context = context;
            _imagenService = imagenService;
            _categoriaService = categoriaService;
        }
        public async Task<Producto> crearProducto(ProductoDto producto)
        {
            var val = await this._imagenService.guardarImagen(producto.imagen);
            var category = await _categoriaService.getCategoria(producto.categoria);
            var product = new Producto
            {
                nombre = producto.nombre,
                precioUnitario = producto.precioUnitario,
                categoriaId = category,
                cantidad = producto.cantidad,
                imgUrl = val
            };
            var elemento = _context.Productos.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<IEnumerable<ProductoAtributo>> addAtributosProductos(ProductoAtributoDto[] productos)
        {
            var prods = productos.Select(x => new ProductoAtributo
            {
                idProducto = x.idProducto,
                idValor = x.idValor
            }).ToList();
            await _context.ProductoAtributos.AddRangeAsync(prods);
            await _context.SaveChangesAsync();
            return prods;
        }
    }
}
