using Application.Core.Pagination;
using Application.MainModule.Common.DTOs.Pagination;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Entities;
using Domain.MainModule.Pagination;
using Domain.MainModule.Repositories;
using Infrastructure.CrossCutting.Enums;
using LinqKit;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace Application.MainModule.Features.AutoFeatures.GetAllAutos;

public sealed class GetAllAutosHandler(IServiceProvider serviceProvider)
    : IRequestHandler<GetAllAutosRequest, PaginationResultDto<GetAllAutosResponse>>
{
    private readonly IMapper _mapper = serviceProvider.GetRequiredService<IMapper>();
    private readonly IAutoRepository _autoRepository = serviceProvider.GetRequiredService<IAutoRepository>();

    public async Task<PaginationResultDto<GetAllAutosResponse>> Handle(GetAllAutosRequest request,
        CancellationToken cancellationToken)
    {
        // Construir filtros
        var whereFilter = BuildWhereFilter(request);

        // Construir parámetros de paginación
        var paginationParameters = BuildPaginationParameters(request, whereFilter);

        // Obtener datos paginados
        var result = await _autoRepository.FindAllPagingAsync(paginationParameters, cancellationToken);

        // Mapear entidades a DTOs
        var entities = result.Entities.ProjectTo<GetAllAutosResponse>(_mapper.ConfigurationProvider).ToList();

        return new PaginationResultDto<GetAllAutosResponse>
        {
            Count = result.Count,
            Entities = entities
        };
    }

    /// <summary>
    /// Construye el filtro Where basado en los parámetros de búsqueda
    /// </summary>
    private Expression<Func<Auto, bool>> BuildWhereFilter(GetAllAutosRequest request)
    {
        // Iniciar con una condición siempre verdadera usando PredicateBuilder
        var predicate = PredicateBuilder.New<Auto>(true);

        // Filtro por marca (búsqueda parcial)
        if (!string.IsNullOrWhiteSpace(request.Marca))
        {
            var marcaFilter = request.Marca.ToUpper().Trim();
            predicate = predicate.And(x => x.Marca.ToUpper().Trim().Contains(marcaFilter));
        }

        // Filtro por modelo (búsqueda parcial)
        if (!string.IsNullOrWhiteSpace(request.Modelo))
        {
            var modeloFilter = request.Modelo.ToUpper().Trim();
            predicate = predicate.And(x => x.Modelo.ToUpper().Trim().Contains(modeloFilter));
        }

        // Filtro por año (exacto)
        if (request.Año.HasValue)
        {
            var añoFilter = request.Año.Value;
            predicate = predicate.And(x => x.Año == añoFilter);
        }

        // Filtro por tipo de auto (exacto)
        if (!string.IsNullOrWhiteSpace(request.TipoAuto))
        {
            var tipoFilter = request.TipoAuto.ToUpper().Trim();
            predicate = predicate.And(x => x.TipoAuto != null && x.TipoAuto.ToUpper().Trim() == tipoFilter);
        }

        // Filtro por color (búsqueda parcial)
        if (!string.IsNullOrWhiteSpace(request.Color))
        {
            var colorFilter = request.Color.ToUpper().Trim();
            predicate = predicate.And(x => x.Color != null && x.Color.ToUpper().Trim().Contains(colorFilter));
        }

        // Filtro por precio mínimo
        if (request.PrecioMinimo.HasValue)
        {
            var precioMin = request.PrecioMinimo.Value;
            predicate = predicate.And(x => x.Precio.HasValue && x.Precio >= precioMin);
        }

        // Filtro por precio máximo
        if (request.PrecioMaximo.HasValue)
        {
            var precioMax = request.PrecioMaximo.Value;
            predicate = predicate.And(x => x.Precio.HasValue && x.Precio <= precioMax);
        }

        return predicate;
    }

    /// <summary>
    /// Construye los parámetros de paginación del dominio
    /// </summary>
    private PaginationParameters<Auto> BuildPaginationParameters(
        GetAllAutosRequest request, 
        Expression<Func<Auto, bool>> whereFilter)
    {
        var parameters = new PaginationParameters<Auto>
        {
            WhereFilter = whereFilter,
            SortType = request.SortType
        };

        // Construir expresión de ordenamiento si se proporciona
        if (!string.IsNullOrWhiteSpace(request.SortField))
        {
            parameters.SortField = BuildSortExpression(request.SortField);
        }
        else
        {
            // Orden por defecto: Id
            parameters.SortField = new OrderByExpression<Auto, int>(x => x.Id).GetLambdaExpression();
        }

        // Si PageSize es 0 o no se proporciona, mostrar todos los registros
        if (request.PageSize == 0)
        {
            parameters.IgnorePagination = true;
            parameters.Start = 0;
            parameters.AmountRows = 0;
        }
        else
        {
            parameters.IgnorePagination = false;
            parameters.Start = request.PageNumber * request.PageSize;
            parameters.AmountRows = request.PageSize;
        }

        return parameters;
    }

    /// <summary>
    /// Construye la expresión de ordenamiento basada en el campo proporcionado
    /// </summary>
    private LambdaExpression? BuildSortExpression(string sortField)
    {
        return sortField.ToLower() switch
        {
            "marca" => new OrderByExpression<Auto, string>(x => x.Marca).GetLambdaExpression(),
            "modelo" => new OrderByExpression<Auto, string>(x => x.Modelo).GetLambdaExpression(),
            "año" or "ano" => new OrderByExpression<Auto, short>(x => x.Año).GetLambdaExpression(),
            "tipoa" or "tipoauto" => new OrderByExpression<Auto, string?>(x => x.TipoAuto ?? string.Empty).GetLambdaExpression(),
            "color" => new OrderByExpression<Auto, string?>(x => x.Color ?? string.Empty).GetLambdaExpression(),
            "precio" => new OrderByExpression<Auto, decimal?>(x => x.Precio ?? 0).GetLambdaExpression(),
            _ => new OrderByExpression<Auto, int>(x => x.Id).GetLambdaExpression() // Orden por defecto
        };
    }
}

