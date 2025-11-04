using Application.Core.Pagination;
using Infrastructure.CrossCutting.Helpers;
using Infrastructure.CrossCutting.TreeExpressions;

namespace Application.Core.Helpers;

public class OrderByExpressionHelper<TEntity> where TEntity : class
{
    public static IOderByExpression? OrderByExpression(string? sortField)
    {
        IOderByExpression? orderByLambda = null;

        if (!string.IsNullOrWhiteSpace(sortField))
        {
            var pascalCaseField = StringHelper.ToPascalCase(sortField);
            var propertyDtoOrderBy = typeof(TEntity).GetProperty(pascalCaseField);
            var typeArguments = new[] { typeof(TEntity), propertyDtoOrderBy!.PropertyType };

            var type = typeof(OrderByExpression<,>).MakeGenericType(typeArguments);

            orderByLambda = (IOderByExpression)Activator.CreateInstance(type,
                TreeExpressionHelper.GetMemberAccessLambda<TEntity>(pascalCaseField))!;
        }

        return orderByLambda;
    }
}