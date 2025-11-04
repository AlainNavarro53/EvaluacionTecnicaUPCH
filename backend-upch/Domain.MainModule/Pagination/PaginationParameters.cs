using System.Linq.Expressions;
using Infrastructure.CrossCutting.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore.Query;

namespace Domain.MainModule.Pagination;

public class PaginationParameters<T> where T : class
{
    public LambdaExpression? SortField { get; set; }
    public SortTypeEnum SortType { get; set; }
    public int Start { get; set; }
    public int AmountRows { get; set; }
    public bool IgnorePagination { get; set; }
    public Expression<Func<T, bool>> WhereFilter { get; set; } = null!;
    public Func<IQueryable<T>, IIncludableQueryable<T, object>>? Includes { get; set; }

    public void AddCondition(Expression<Func<T, bool>> newRestriction)
    {
        WhereFilter = WhereFilter.And(newRestriction);
    }

    public void OrCondition(Expression<Func<T, bool>> newRestriction)
    {
        WhereFilter = WhereFilter.Or(newRestriction);
    }
}