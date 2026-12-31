using FluentValidation;
using nuevaApiAspNet.DTOs;
using System.Globalization;

namespace nuevaApiAspNet.validators
{
    public class ValidatorProducto : AbstractValidator<ProductoDto>
    {
        public ValidatorProducto()
        {
            RuleFor(x => x.nombre).MaximumLength(50).WithMessage("el tamaño del nombre debe ser a lo sumo 50 caracteres");
            RuleFor(x => x.nombre).NotEmpty().WithMessage("el nombre del producto no puede ser nulo");
            RuleFor(x => x.cantidad).GreaterThanOrEqualTo(0).WithMessage("las unidades en existencia no pueden ser negativas");
            RuleFor(x => x.cantidad).NotNull().WithMessage("no pueden haber unidades nulas");
            RuleFor(x => x.categoria).MaximumLength(50).WithMessage("la subcategoria no debe superar los 50 caracteres");
            RuleFor(x => x.categoria).NotEmpty().WithMessage("el nombre de la categoria no puede ser nulo");
            RuleFor(x => x.precioUnitario).GreaterThan(0).WithMessage("el precio del producto no puede ser de 0 o inferior");
            RuleFor(x => x.precioUnitario).NotNull().WithMessage("el precio no puede ser nulo");
            RuleFor(x => x.nombre).Must(nombre => double.TryParse(nombre, NumberStyles.Any, CultureInfo.InvariantCulture, out _) == false).WithMessage("el nombre no debe ser numerico");
            RuleFor(x => x.cantidad).Must(cantidad => int.TryParse(cantidad.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out _) == true).WithMessage("la cantidad debe ser numerico");
            RuleFor(x => x.categoria).Must(subcategoria => double.TryParse(subcategoria, NumberStyles.Any, CultureInfo.InvariantCulture, out _) == false).WithMessage("la descripcion no debe ser numerico");
            RuleFor(x => x.precioUnitario).Must(precio => double.TryParse(precio.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out _) == true).WithMessage("el precio debe ser numerico");
            RuleFor(x => x.imagen).NotNull().WithMessage("debe subir un archivo para la imagen del producto");
        }
    }
}
