using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;
using nuevaApiAspNet.services;
using nuevaApiAspNet.validators;

namespace nuevaApiAspNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;
        private readonly IValidator<ProductoDto> _validator;
        private readonly IAtributoService _atributoService;

        public ProductoController(IProductoService productoService, IValidator<ProductoDto> validator, IAtributoService atributoService)
        {
            _productoService = productoService;
            _validator = validator;
            _atributoService = atributoService;
        }
        [HttpPost]
        public async Task<ActionResult<Producto>> addProducto([FromForm] ProductoDto producto)
        {
            var valid = await _validator.ValidateAsync(producto);
            Console.WriteLine(producto.nombre);
            Console.WriteLine(producto.precioUnitario);
            Console.WriteLine(producto.cantidad);
            Console.WriteLine(producto.categoria);
            Console.WriteLine(producto.imagen);
            try
            {
                if (!valid.IsValid)
                    throw new ArgumentException();
                var result = await _productoService.crearProducto(producto);
                return Ok(producto);
            }
            catch(Exception ex)
            {
                Console.WriteLine(valid.ToString());
                return BadRequest(valid.Errors.Select(e => e.ErrorMessage));
            }
        }
        [HttpPost("atributos")]
        public async Task<ActionResult<IEnumerable<Atributo>>> agregarAtributos(Atributo[] attr)
        {
            var len = attr.ToList().Where(x => x.nombre.Length > 40 || x.tipoDato.Length > 40).ToArray().Length;
            var spaces = attr.ToList().Where(x => string.IsNullOrWhiteSpace(x.nombre)).ToArray().Length;
            if (len > 0 || spaces > 0)
            {
                return BadRequest("no se pueden enviar datos vacios, ni nombres mayores a 40 caracteres");
            }
            else
            {
                var req = await _atributoService.addAtributo(attr);
                return Ok(req);
            }
        }
        
        [HttpPost("valores")]
        //en el body de la request desde el frontend los nombres de los atributos son "atributos" y "valores"
        public async Task<ActionResult<IEnumerable<Valor>>> agregarValores(addValorDto valor)
        {
            var valores = valor.Valores;
            var atributos = valor.Atributos;
            var nulos = valores?.ToList().Where(x => string.IsNullOrWhiteSpace(x)).Count();
            var mayores = valores?.ToList().Where(x => x.Length > 60).Count();
            if (nulos > 0 || mayores > 0)
                return BadRequest("no pueden haber valores nulos en la lista ni mayores a 60 caracteres");
            else
            {
                var elements = atributos?.ToList().Select(x => new ValorDto
                {
                    AtributoId = x.Id,
                }).ToList();
                var vals = elements?.Zip(valores.ToList(),(l1, l2) =>
                {
                    l1.valorAtributo = l2;
                    return l1;
                }).ToList();
                var validos = await _atributoService.addValor(vals.ToArray());
                return Ok(validos);
            }
        }
        [HttpPost("productoAtributos")]
        public async Task<ActionResult<IEnumerable<ProductoAtributo>>> addAtributos(ProductoAtributoDto[] productos)
        {
            var valid = productos.ToList().Where(x => x.idValor != 0 && x.idProducto != 0).ToList();
            if (valid.Count > 0)
            {
                var validos = await _productoService.addAtributosProductos(productos);
                return Ok(validos);
            }
            else
                return BadRequest("uno o mas datos estan vacios");
        }
    }
}
