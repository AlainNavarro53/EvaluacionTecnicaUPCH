using System.Linq.Expressions;
using Domain.MainModule.Pagination;
using Domain.MainModule.Repositories;
using FluentValidation;
using Infrastructure.CrossCutting.Enums;
using Infrastructure.CrossCutting.Exceptions;
using Infrastructure.CrossCutting.Wrapper;
using Infrastructure.Data.MainModule.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.MainModule.Repositories;

public class BaseRepository<T>(DataContext context) : IBaseRepository<T>
    where T : class
{
    protected readonly DataContext Context = context;

    public async Task AddAsync(T entity, CancellationToken cancellationToken, IValidator<T>? validation = null)
    {
        await ValidateAsync(entity, validation);
        await Context.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await Context.AddRangeAsync(entities);
    }

    public async Task UpdateAsync(T entity, IValidator<T>? validation = null)
    {
        await ValidateAsync(entity, validation);
        Context.Update(entity);
    }

    public void UpdateRange(IEnumerable<T> entities)
    {
        Context.UpdateRange(entities);
    }

    public async Task RemoveAsync(T entity, IValidator<T>? validation = null)
    {
        await ValidateAsync(entity, validation);
        Context.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        Context.RemoveRange(entities);
    }

    public Task<T?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var keyProperty = Context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties
            .Select(x => x.Name).Single();
        return Context.Set<T>().FirstOrDefaultAsync(x => EF.Property<int>(x, keyProperty) == id, cancellationToken);
    }

    public IQueryable<T> AsQueryable()
    {
        return Context.Set<T>().AsNoTracking();
    }

    public virtual IQueryable<T> Find(Expression<Func<T, bool>> predicate, bool @readonly = true,
        bool splitQuery = false)
    {
        IQueryable<T> query = Context.Set<T>();

        if (@readonly)
            query = query.AsNoTracking();

        if (splitQuery)
            query = query.AsSplitQuery();

        return query.Where(predicate);
    }

    public virtual async Task<PaginationResult<T>> FindAllPagingAsync(
        PaginationParameters<T> parameters, CancellationToken cancellationToken, bool @readonly = true)
    {
        var paging = GetDataWithFilter(parameters, @readonly);
        return await PagingAsync(parameters, cancellationToken, paging);
    }

    private static async Task ValidateAsync(T entity, IValidator<T>? validation)
    {
        if (validation is not null)
        {
            var validationResult = await validation.ValidateAsync(entity);
            if (validationResult.Errors.Any())
                throw new WarningException(validationResult.Errors.First().ErrorMessage);
        }
    }

    protected IQueryable<T> GetDataWithFilter(PaginationParameters<T> parameters, bool @readonly = true)
    {
        var dbSet = parameters.Includes != null
            ? parameters.Includes(Context.Set<T>())
            : (IQueryable<T>)Context.Set<T>();

        var query = @readonly ? dbSet.AsNoTracking() : dbSet;

        if (parameters.WhereFilter is not null)
            query = query.Where(parameters.WhereFilter);

        return query;
    }

    protected async Task<PaginationResult<TNewEntity>> PagingAsync<TNewEntity>(
        PaginationParameters<TNewEntity> parameters, CancellationToken cancellationToken,
        IQueryable<TNewEntity> pagingQuery) where TNewEntity : class
    {
        if (parameters.SortField != null)
            pagingQuery = parameters.SortType == SortTypeEnum.Ascending
                ? Queryable.OrderBy(pagingQuery, (dynamic)parameters.SortField)
                : Queryable.OrderByDescending(pagingQuery, (dynamic)parameters.SortField);

        return new PaginationResult<TNewEntity>
        {
            Count = await pagingQuery.CountAsync(cancellationToken),
            Entities = parameters.IgnorePagination
                ? pagingQuery
                : pagingQuery.Skip(parameters.Start).Take(parameters.AmountRows)
        };
    }
}