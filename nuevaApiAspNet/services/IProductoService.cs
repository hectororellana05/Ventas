using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public interface IProductoService
    {
        public Task<Producto> crearProducto(ProductoDto producto);
        public Task<IEnumerable<ProductoAtributo>> addAtributosProductos(ProductoAtributoDto[] productos);
    }
}
