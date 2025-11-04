namespace Application.MainModule.Common.DTOs.User;

public class UserSession
{
    public bool IsAuthenticated { get; set; } = false;

    public string UserId { get; set; } = "System";
    public string UserName { get; set; } = "Unknown";
    public string FullName { get; set; } = "Unknown";

    public string TypeRole { get; set; } = string.Empty;

    public string BankId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
}