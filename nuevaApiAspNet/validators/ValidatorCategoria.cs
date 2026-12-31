using FluentValidation;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.services;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace nuevaApiAspNet.validators
{
    public class ValidatorCategoria : AbstractValidator<CategoriaDto>
    {
        public ValidatorCategoria()
        {
            RuleFor(x => x.nombre).MaximumLength(50).WithMessage("el nombre no puede pasar los 50 caracteres");
            RuleFor(x => x.descripcion).MaximumLength(50).WithMessage("la descripcion no puede exceder los 50 caracteres");
            RuleFor(x => x.subcategoria).MaximumLength(50).WithMessage("la subcategoria no puede exceder los 50 caracteres");
            RuleFor(x => x.nombre).NotEmpty().WithMessage("el nombre actual es nulo");
            RuleFor(x => x.descripcion).NotEmpty().WithMessage("el nombre actual es nulo");
            RuleFor(x => x.subcategoria).NotEmpty().WithMessage("el nombre actual es nulo");
            RuleFor(x => x.nombre).Must(nombre => double.TryParse(nombre, NumberStyles.Any, CultureInfo.InvariantCulture, out _) == false).WithMessage("el nombre no debe ser numerico");
            RuleFor(x => x.descripcion).Must(descripcion => double.TryParse(descripcion, NumberStyles.Any, CultureInfo.InvariantCulture, out _) == false).WithMessage("la descripcion no debe ser numerico");
            RuleFor(x => x.subcategoria).Must(subcategoria => double.TryParse(subcategoria, NumberStyles.Any, CultureInfo.InvariantCulture, out _) == false).WithMessage("la descripcion no debe ser numerico");
        }
    }
}
