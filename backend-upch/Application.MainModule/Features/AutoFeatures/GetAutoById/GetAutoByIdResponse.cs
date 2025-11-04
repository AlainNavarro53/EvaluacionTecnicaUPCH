namespace Application.MainModule.Features.AutoFeatures.GetAutoById;

public sealed record GetAutoByIdResponse(
    int Id,
    string Marca,
    string Modelo,
    short Año,
    string? TipoAuto,
    short? CantidadAsientos,
    string? Color,
    string? Vin,
    decimal? Precio,
    DateTime CreatedAt,
    string? CreatedBy,
    DateTime? LastModifiedByAt,
    string? LastModifiedBy
);

