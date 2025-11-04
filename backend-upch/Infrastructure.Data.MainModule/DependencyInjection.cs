using Domain.MainModule.Repositories;
using Infrastructure.Data.MainModule.Context;
using Infrastructure.Data.MainModule.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data.MainModule;

public static class DependencyInjection
{
    public static IServiceCollection InjectInfrastructureDependencies(this IServiceCollection services,
        IConfiguration configuration)
    {
        AddDefaultContext(services, configuration);

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddDependencyInjectionRepository();
        return services;
    }

    private static void AddDependencyInjectionRepository(this IServiceCollection services)
    {
        services.AddScoped<IAutoRepository, AutoRepository>();
    }

    private static void AddDefaultContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<DataContext>(opt =>
        {
            opt.UseSqlServer(connectionString,
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(10, TimeSpan.FromSeconds(30), null);
                });
            opt.EnableSensitiveDataLogging();
        });
    }
}