using System.Linq.Expressions;

namespace Application.Core.Pagination;

public class OrderByExpression<TEntity, TProperty>(Expression<Func<TEntity, TProperty>> sort) : IOderByExpression
{
    public LambdaExpression GetLambdaExpression()
    {
        return sort;
    }
}