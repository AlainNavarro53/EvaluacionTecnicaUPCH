using System.Security.Claims;
using Application.MainModule.Common.DTOs.User;
using Application.MainModule.Common.Interfaces;
using Infrastructure.CrossCutting.Constants;
using Microsoft.AspNetCore.Http;

namespace Application.MainModule.Common.Services;

public sealed class CurrentSessionAppService(IHttpContextAccessor httpContextAccessor) : ICurrentSessionAppService
{
    public UserSession GetCurrentUser()
    {
        var httpContext = httpContextAccessor.HttpContext;

        // Probablemente se está inicializando la aplicación.
        if (httpContext is null)
            return new UserSession();

        // El Http Request existe pero es un usuario no autenticado
        if (!httpContext.User!.Identity!.IsAuthenticated)
            return new UserSession();

        var isAuthenticated = httpContext.User.Identity!.IsAuthenticated;

        var (userIdLogin, userNameLogin, fullNameLoginClaim, typeRoleLoginClaim, bankIdLoginClaim, userRolIdLoginClaim,
            userRolCodeLoginClaim) = GetClaims(httpContext);

        return new UserSession
        {
            IsAuthenticated = isAuthenticated,
            UserId = userIdLogin,
            UserName = userNameLogin,
            FullName = fullNameLoginClaim,
            TypeRole = typeRoleLoginClaim,
            BankId = bankIdLoginClaim,
            RoleId = userRolIdLoginClaim,
            RoleCode = userRolCodeLoginClaim
        };
    }

    private static (string userIdLogin, string userNameLogin, string fullNameLoginClaim, string typeRoleLoginClaim,
        string bankIdLoginClaim, string userRoleIdLoginClaim, string userRolCodeLoginClaim) GetClaims(
            HttpContext httpContext)
    {
        var userIdLoginClaim = httpContext.User.FindFirstValue(ClaimTypes.Sid) ?? "Unknown";
        var userNameLoginClaim = httpContext.User!.FindFirstValue(ClaimTypeConst.UserName) ?? "Unknown";
        var fullNameLoginClaim = httpContext.User.FindFirstValue(ClaimTypeConst.FullName) ?? "Unknown";

        var userRoleIdLoginClaim = httpContext.User.FindFirstValue(ClaimTypeConst.UserRoleId) ?? "Unknown";
        var typeRoleLoginClaim = httpContext.User.FindFirstValue(ClaimTypeConst.TypeRole) ?? "Unknown";
        var bankIdLoginClaim = httpContext.User.FindFirstValue(ClaimTypeConst.BankId) ?? "Unknown";
        var userRolCodeLoginClaim = httpContext.User.FindFirstValue(ClaimTypeConst.UserRoleCode) ?? "Unknown";
        return (userIdLoginClaim, userNameLoginClaim, fullNameLoginClaim, typeRoleLoginClaim, bankIdLoginClaim,
            userRoleIdLoginClaim, userRolCodeLoginClaim);
    }
}