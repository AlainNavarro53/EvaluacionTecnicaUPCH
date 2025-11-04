using Application.Core.Behaviors;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MainModule;

public static class DependencyInjection
{
    public static IServiceCollection InjectApplicationDependencies(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddAutoMapper(assembly);
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddDependencyInjectionService();
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

        return services;
    }

    private static void AddDependencyInjectionService(this IServiceCollection services)
    {
        services.AddScoped<ICurrentSessionAppService, CurrentSessionAppService>();
    }
}