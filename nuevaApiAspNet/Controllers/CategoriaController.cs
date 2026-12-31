using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;
using nuevaApiAspNet.services;

namespace nuevaApiAspNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _ICategoriaService;
        private readonly IValidator<CategoriaDto> _validator;
        public CategoriaController(ICategoriaService ICategoriaService, IValidator<CategoriaDto> validator)
        {
            _validator = validator;
            _ICategoriaService = ICategoriaService;
        }

        [HttpPost("category")]
        [Authorize]
        public async Task<ActionResult<Categoria>> agregarCategoria(CategoriaDto categoria)
        {
            var val = await _validator.ValidateAsync(categoria);
            try
            {
                if (!val.IsValid)
                    throw new Exception();
                var result = await this._ICategoriaService.AgregarCategoria(categoria);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(val.Errors.Select(e => e.ErrorMessage));
            }
        }
    }
}
