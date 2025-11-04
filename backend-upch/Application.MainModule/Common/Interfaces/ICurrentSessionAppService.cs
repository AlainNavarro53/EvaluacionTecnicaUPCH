using Application.MainModule.Common.DTOs.User;

namespace Application.MainModule.Common.Interfaces;

public interface ICurrentSessionAppService
{
    UserSession GetCurrentUser();
}