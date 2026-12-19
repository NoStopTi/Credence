namespace SkeletonApp.Infrastructure.UserContext.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "Authentication:Jwt";

    public string SecretKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; init; } = 60;
    public int RefreshTokenExpirationDays { get; init; } = 7;
    public int ClientAccessTokenExpirationMinutes { get; init; } = 15;
}
