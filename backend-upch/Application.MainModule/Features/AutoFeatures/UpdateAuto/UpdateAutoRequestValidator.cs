using FluentValidation;

namespace Application.MainModule.Features.AutoFeatures.UpdateAuto;

public sealed class UpdateAutoRequestValidator : AbstractValidator<UpdateAutoRequest>
{
    public UpdateAutoRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("El ID es requerido");

        RuleFor(x => x.Marca)
            .NotEmpty()
            .NotNull()
            .MaximumLength(100)
            .WithMessage("La marca es requerida y no puede exceder 100 caracteres");

        RuleFor(x => x.Modelo)
            .NotEmpty()
            .NotNull()
            .MaximumLength(100)
            .WithMessage("El modelo es requerido y no puede exceder 100 caracteres");

        RuleFor(x => x.Año)
            .GreaterThan((short)1900)
            .LessThanOrEqualTo((short)(DateTime.Now.Year + 1))
            .WithMessage($"El año debe estar entre 1900 y {DateTime.Now.Year + 1}");

        RuleFor(x => x.TipoAuto)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.TipoAuto))
            .WithMessage("El tipo de auto no puede exceder 50 caracteres");

        RuleFor(x => x.CantidadAsientos)
            .GreaterThan((short)0)
            .LessThanOrEqualTo((short)50)
            .When(x => x.CantidadAsientos.HasValue)
            .WithMessage("La cantidad de asientos debe estar entre 1 y 50");

        RuleFor(x => x.Color)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Color))
            .WithMessage("El color no puede exceder 50 caracteres");

        RuleFor(x => x.Vin)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Vin))
            .WithMessage("El VIN no puede exceder 50 caracteres");

        RuleFor(x => x.Precio)
            .GreaterThan(0)
            .When(x => x.Precio.HasValue)
            .WithMessage("El precio debe ser mayor a 0");
    }
}

