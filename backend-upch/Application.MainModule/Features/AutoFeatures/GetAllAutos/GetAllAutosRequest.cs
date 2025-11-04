using Application.MainModule.Common.DTOs.Pagination;
using Infrastructure.CrossCutting.Enums;
using MediatR;

namespace Application.MainModule.Features.AutoFeatures.GetAllAutos;

/// <summary>
/// Request para obtener todos los autos con paginación y filtros opcionales
/// </summary>
public sealed record GetAllAutosRequest : IRequest<PaginationResultDto<GetAllAutosResponse>>
{
    // Parámetros de paginación (opcional - si PageSize es 0 o null, se muestran todos)
    /// <summary>
    /// Número de página (base 0). Por defecto: 0
    /// </summary>
    public int PageNumber { get; init; } = 0;

    /// <summary>
    /// Tamaño de página (cantidad de registros por página). Por defecto: 10. Si es 0, muestra todos.
    /// </summary>
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Campo por el cual ordenar (marca, modelo, año, tipoAuto, color, precio). Por defecto: Id
    /// </summary>
    public string? SortField { get; init; }

    /// <summary>
    /// Tipo de ordenamiento (0 = Ascendente, 1 = Descendente). Por defecto: Ascendente
    /// </summary>
    public SortTypeEnum SortType { get; init; } = SortTypeEnum.Ascending;

    // Filtros opcionales
    /// <summary>
    /// Filtro por marca (búsqueda parcial, case-insensitive)
    /// </summary>
    public string? Marca { get; init; }

    /// <summary>
    /// Filtro por modelo (búsqueda parcial, case-insensitive)
    /// </summary>
    public string? Modelo { get; init; }

    /// <summary>
    /// Filtro por año exacto
    /// </summary>
    public short? Año { get; init; }

    /// <summary>
    /// Filtro por tipo de auto (exacto, case-insensitive) - ej: Sedan, SUV, Hatchback
    /// </summary>
    public string? TipoAuto { get; init; }

    /// <summary>
    /// Filtro por color (búsqueda parcial, case-insensitive)
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    /// Filtro por rango de precio mínimo (incluido)
    /// </summary>
    public decimal? PrecioMinimo { get; init; }

    /// <summary>
    /// Filtro por rango de precio máximo (incluido)
    /// </summary>
    public decimal? PrecioMaximo { get; init; }
}

