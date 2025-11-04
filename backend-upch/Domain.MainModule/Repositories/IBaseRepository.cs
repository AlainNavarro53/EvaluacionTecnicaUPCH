using System.Linq.Expressions;
using Domain.MainModule.Pagination;
using FluentValidation;
using Infrastructure.CrossCutting.Wrapper;

namespace Domain.MainModule.Repositories;

public interface IBaseRepository<T> where T : class
{
    Task AddAsync(T entity, CancellationToken cancellationToken, IValidator<T>? validation = null);
    Task AddRangeAsync(IEnumerable<T> entities);
    Task UpdateAsync(T entity, IValidator<T>? validation = null);
    void UpdateRange(IEnumerable<T> entities);
    Task RemoveAsync(T entity, IValidator<T>? validation = null);
    void RemoveRange(IEnumerable<T> entities);
    Task<T?> GetAsync(int id, CancellationToken cancellationToken);
    IQueryable<T> AsQueryable();
    IQueryable<T> Find(Expression<Func<T, bool>> predicate, bool @readonly = true, bool splitQuery = false);

    Task<PaginationResult<T>> FindAllPagingAsync(PaginationParameters<T> parameters,
        CancellationToken cancellationToken, bool @readonly = true);
}