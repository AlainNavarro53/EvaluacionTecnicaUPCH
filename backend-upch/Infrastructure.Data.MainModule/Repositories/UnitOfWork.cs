using Domain.MainModule.Repositories;
using Infrastructure.Data.MainModule.Context;

namespace Infrastructure.Data.MainModule.Repositories;

public class UnitOfWork(DataContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}