namespace Payroll.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int MinimumKeyLength = 32;

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;

    /// <summary>HMAC signing key; supplied through environment/user config, never committed.</summary>
    public string SigningKey { get; init; } = string.Empty;

    public int ExpiryMinutes { get; init; } = 60;
}
