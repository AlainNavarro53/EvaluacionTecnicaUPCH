using System.Linq.Expressions;

namespace Application.Core.Pagination;

public interface IOderByExpression
{
    LambdaExpression GetLambdaExpression();
}