using Domain.MainModule.Entities;
using Domain.MainModule.Repositories;
using FluentValidation;
using Infrastructure.CrossCutting.Constants;
using Microsoft.EntityFrameworkCore;

namespace Domain.MainModule.Validators.AutoValidators;

/// <summary>
/// Validador de dominio para crear un Auto
/// Valida reglas de negocio que requieren acceso al repositorio
/// </summary>
public sealed class CreateAutoValidator : AbstractValidator<Auto>
{
    private readonly IAutoRepository _autoRepository;

    public CreateAutoValidator(IAutoRepository autoRepository)
    {
        _autoRepository = autoRepository;

        // Validar formato del VIN (si se proporciona)
        RuleFor(x => x.Vin)
            .Must(vin => IsValidVinFormat(vin))
            .When(x => !string.IsNullOrWhiteSpace(x.Vin))
            .WithMessage("El VIN debe tener 17 caracteres alfanuméricos válidos");

        // Validar que el VIN sea único (si se proporciona)
        RuleFor(x => x)
            .MustAsync((auto, cancellationToken) => VinUnique(auto, cancellationToken))
            .When(x => !string.IsNullOrWhiteSpace(x.Vin))
            .WithMessage("Ya existe un auto con el mismo VIN");

        // Validar año razonable (no futuro más allá de 1 año)
        RuleFor(x => x.Año)
            .LessThanOrEqualTo((short)(DateTime.Now.Year + 1))
            .WithMessage($"El año no puede ser mayor a {DateTime.Now.Year + 1}");

        // Validar que no exista una combinación duplicada de Marca+Modelo+Año+VIN
        // (opcional, dependiendo de las reglas de negocio)
        RuleFor(x => x)
            .MustAsync((auto, cancellationToken) => AutoNotDuplicate(auto, cancellationToken))
            .WithMessage("Ya existe un auto con la misma marca, modelo y año");
    }

    /// <summary>
    /// Valida el formato del VIN (Vehicle Identification Number)
    /// Un VIN válido debe tener 17 caracteres alfanuméricos (sin I, O, Q para evitar confusión)
    /// </summary>
    private bool IsValidVinFormat(string? vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
            return true; // VIN es opcional

        // VIN debe tener exactamente 17 caracteres
        if (vin.Length != 17)
            return false;

        // VIN debe ser alfanumérico (puede incluir letras y números)
        // Nota: En la práctica, algunos VINs pueden tener guiones, pero en este caso
        // asumimos que el VIN se almacena sin guiones
        return vin.All(c => char.IsLetterOrDigit(c) && c != 'I' && c != 'O' && c != 'Q');
    }

    /// <summary>
    /// Valida que el VIN sea único en el sistema
    /// </summary>
    private async Task<bool> VinUnique(Auto auto, CancellationToken cancellationToken)
    {
        var existingAuto = await _autoRepository
            .Find(p => p.Vin != null && p.Vin.ToUpper().Trim() == auto.Vin!.ToUpper().Trim())
            .Select(p => new { p.Id })
            .FirstOrDefaultAsync(cancellationToken);

        // Retorna true si no existe o si es el mismo auto (para updates)
        return existingAuto is null || existingAuto.Id == auto.Id;
    }

    /// <summary>
    /// Valida que no exista un auto duplicado con la misma marca, modelo y año
    /// Esta validación es opcional dependiendo de las reglas de negocio
    /// </summary>
    private async Task<bool> AutoNotDuplicate(Auto auto, CancellationToken cancellationToken)
    {
        // Buscar si existe un auto con la misma marca, modelo y año
        var existingAuto = await _autoRepository
            .Find(p => p.Marca.ToUpper().Trim() == auto.Marca.ToUpper().Trim() &&
                       p.Modelo.ToUpper().Trim() == auto.Modelo.ToUpper().Trim() &&
                       p.Año == auto.Año)
            .Select(p => new { p.Id })
            .FirstOrDefaultAsync(cancellationToken);

        // Opción 1: Permitir múltiples autos con misma marca/modelo/año (return true)
        // Opción 2: No permitir duplicados (return false)
        // 
        // Para este caso, asumimos que se permiten duplicados porque pueden haber
        // múltiples unidades del mismo modelo/año. Si las reglas de negocio requieren
        // unicidad, cambiar a: return existingAuto is null;
        return true;
    }
}

