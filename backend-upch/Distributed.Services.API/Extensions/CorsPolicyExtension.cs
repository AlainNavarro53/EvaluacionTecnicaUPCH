namespace Distributed.Services.API.Extensions;

public static class CorsPolicyExtension
{
    public static IServiceCollection ConfigureCorsPolicy(this IServiceCollection services,
        ConfigurationManager configuration)
    {
        var allowedOrigins = configuration.GetValue<string>("AllowedOrigins")?.Split(";")
            .Select(value => value.TrimEnd('/')).ToArray();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder => builder
                .WithOrigins(allowedOrigins!)
                .AllowAnyMethod()
                .AllowAnyHeader());
        });
        return services;
    }
}