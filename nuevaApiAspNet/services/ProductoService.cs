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
            var prods = new List<ProductoAtributo>();
            var invalids = _context.ProductoAtributos.ToList().
                Where(x => productos.Select(y => (y.idValor, y.idProducto)).
                ToList().Contains((x.idValor, x.idProducto)) == true).ToList();
            if(invalids.Count == 0)
            {
                prods = productos.Select(x => new ProductoAtributo
                {
                    idProducto = x.idProducto,
                    idValor = x.idValor
                }).ToList();
                await _context.ProductoAtributos.AddRangeAsync(prods);
                await _context.SaveChangesAsync();
            }
            else
            {
                prods = invalids.Select(x => new ProductoAtributo
                {
                    idProducto = x.idProducto,
                    idValor = x.idValor
                }).ToList();
            }
            return prods;
        }
    }
}
