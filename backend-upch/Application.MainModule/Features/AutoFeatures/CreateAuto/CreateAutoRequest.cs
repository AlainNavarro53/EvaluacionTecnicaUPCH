using MediatR;

namespace Application.MainModule.Features.AutoFeatures.CreateAuto;

public sealed record CreateAutoRequest(
    string Marca,
    string Modelo,
    short Año,
    string? TipoAuto,
    short? CantidadAsientos,
    string? Color,
    string? Vin,
    decimal? Precio
) : IRequest<string>;

