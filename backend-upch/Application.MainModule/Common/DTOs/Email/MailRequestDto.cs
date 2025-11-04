using Microsoft.AspNetCore.Http;

namespace Application.MainModule.Common.DTOs.Email;

public sealed class MailRequestDto
{
    public List<string> To { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public List<IFormFile>? Attachments { get; set; }
}