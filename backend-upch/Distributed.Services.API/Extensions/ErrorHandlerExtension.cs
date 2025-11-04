using System.Net;
using Infrastructure.CrossCutting.Exceptions;
using Infrastructure.CrossCutting.Extensions;
using Infrastructure.CrossCutting.Wrapper;
using Microsoft.AspNetCore.Diagnostics;

namespace Distributed.Services.API.Extensions;

public static class ErrorHandlerExtension
{
    public static void UseErrorHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature == null) return;

                context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                context.Response.ContentType = "application/json";

                context.Response.StatusCode = contextFeature.Error switch
                {
                    BadRequestException => (int)HttpStatusCode.BadRequest,
                    OperationCanceledException => (int)HttpStatusCode.ServiceUnavailable,
                    NotFoundException => (int)HttpStatusCode.NotFound,
                    WarningException => (int)HttpStatusCode.OK,
                    _ => (int)HttpStatusCode.InternalServerError
                };

                var errorResponse = new JsonExceptionResult
                {
                    StatusCode = context.Response.StatusCode,
                    Warning = contextFeature.Error.GetType() == typeof(WarningException),
                    Message = contextFeature.Error.GetBaseException().Message
                };

                await context.Response.WriteAsync(errorResponse.SerializeWithCamelCase());
            });
        });
    }
}