using MediatR;

namespace Application.MainModule.Features.AutoFeatures.UpdateAuto;

public sealed record UpdateAutoRequest(
    int Id,
    string Marca,
    string Modelo,
    short Año,
    string? TipoAuto,
    short? CantidadAsientos,
    string? Color,
    string? Vin,
    decimal? Precio
) : IRequest<string>;

