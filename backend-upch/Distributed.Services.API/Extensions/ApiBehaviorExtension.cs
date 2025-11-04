using Microsoft.AspNetCore.Mvc;

namespace Distributed.Services.API.Extensions;

public static class ApiBehaviorExtension
{
    public static IServiceCollection ConfigureApiBehavior(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
        return services;
    }
}