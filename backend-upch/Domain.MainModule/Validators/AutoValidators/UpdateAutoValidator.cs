using Domain.MainModule.Entities;
using Domain.MainModule.Repositories;
using FluentValidation;
using Infrastructure.CrossCutting.Constants;
using Microsoft.EntityFrameworkCore;

namespace Domain.MainModule.Validators.AutoValidators;

/// <summary>
/// Validador de dominio para actualizar un Auto
/// Valida reglas de negocio que requieren acceso al repositorio
/// </summary>
public sealed class UpdateAutoValidator : AbstractValidator<Auto>
{
    private readonly IAutoRepository _autoRepository;

    public UpdateAutoValidator(IAutoRepository autoRepository)
    {
        _autoRepository = autoRepository;

        // Validar formato del VIN (si se proporciona)
        RuleFor(x => x.Vin)
            .Must(vin => IsValidVinFormat(vin))
            .When(x => !string.IsNullOrWhiteSpace(x.Vin))
            .WithMessage("El VIN debe tener 17 caracteres alfanuméricos válidos");

        // Validar que el VIN sea único (excepto para el mismo auto)
        RuleFor(x => x)
            .MustAsync((auto, cancellationToken) => VinUniqueForUpdate(auto, cancellationToken))
            .When(x => !string.IsNullOrWhiteSpace(x.Vin))
            .WithMessage("Ya existe otro auto con el mismo VIN");

        // Validar que el auto existe antes de actualizar
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("El ID del auto es requerido");

        // Validar año razonable
        RuleFor(x => x.Año)
            .LessThanOrEqualTo((short)(DateTime.Now.Year + 1))
            .WithMessage($"El año no puede ser mayor a {DateTime.Now.Year + 1}");
    }

    /// <summary>
    /// Valida el formato del VIN (Vehicle Identification Number)
    /// </summary>
    private bool IsValidVinFormat(string? vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
            return true; // VIN es opcional

        if (vin.Length != 17)
            return false;

        return vin.All(c => char.IsLetterOrDigit(c) && c != 'I' && c != 'O' && c != 'Q');
    }

    /// <summary>
    /// Valida que el VIN sea único, excluyendo el auto actual
    /// </summary>
    private async Task<bool> VinUniqueForUpdate(Auto auto, CancellationToken cancellationToken)
    {
        var existingAuto = await _autoRepository
            .Find(p => p.Vin != null && 
                       p.Vin.ToUpper().Trim() == auto.Vin!.ToUpper().Trim() &&
                       p.Id != auto.Id) // Excluir el auto actual
            .Select(p => new { p.Id })
            .FirstOrDefaultAsync(cancellationToken);

        // Retorna true si no existe otro auto con el mismo VIN
        return existingAuto is null;
    }
}

