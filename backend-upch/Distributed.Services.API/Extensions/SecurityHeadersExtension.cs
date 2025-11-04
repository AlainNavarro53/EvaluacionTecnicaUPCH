using Microsoft.Extensions.Primitives;

namespace Distributed.Services.API.Extensions;

public class SecurityHeadersExtension(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.Append("X-Content-Type-Options", new StringValues("nosniff"));
        context.Response.Headers.Append("Content-Security-Policy",
            new StringValues(
                "default-src 'self' data:; style-src 'self' 'unsafe-inline'; img-src 'self' data: validator.swagger.io; script-src 'self' https: 'unsafe-inline';connect-src * ws: http: https: 'self';"));
        context.Response.Headers.Append("X-Frame-Options", new StringValues("deny"));
        context.Response.Headers.Append("X-XSS-Protection", new StringValues("1; mode=block"));
        context.Response.Headers.Append("X-Permitted-Cross-Domain-Policies", new StringValues("none"));
        context.Response.Headers.Append("Referrer-Policy", new StringValues("no-referrer"));
        context.Response.Headers.Append("Permissions-Policy", new StringValues("none"));

        await next(context);
    }
}