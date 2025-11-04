using System.Linq.Expressions;
using LinqKit;

namespace Application.Core.Pagination;

public static class ExpressionHelper
{
    public static Expression<Func<TEntity, bool>> AddCondition<TEntity>(
        this Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, bool>> newRestriction)
    {
        return predicate.And(newRestriction);
    }
}