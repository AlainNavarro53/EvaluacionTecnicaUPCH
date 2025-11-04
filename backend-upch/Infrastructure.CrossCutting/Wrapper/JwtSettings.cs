namespace Infrastructure.CrossCutting.Wrapper;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string Key { get; set; } = null!;
    public int LifetimeInMinutes { get; set; } = 180;
}