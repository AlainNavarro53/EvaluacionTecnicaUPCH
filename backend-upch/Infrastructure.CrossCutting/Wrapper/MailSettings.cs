namespace Infrastructure.CrossCutting.Wrapper;

public sealed class MailSettings
{
    public string? DisplayName { get; set; }
    public string? From { get; set; }
    public string? ToTest { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Host { get; set; }
    public int Port { get; set; }
    public bool UseSsl { get; set; }
    public bool UseStartTls { get; set; }

    public SendNotificationSettings SendNotification { get; set; }
}

public sealed class SendNotificationSettings
{
    public string? UrlLogoInTemplate { get; set; }

    public string? UrlGoToViewDetailInTemplat { get; set; }
}