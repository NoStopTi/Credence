namespace SkeletonApp.Application.UserContext.Settings;

public sealed class TwoFactorSettings
{
    public const string SectionName = "Authentication:TwoFactor";

    public int TemporaryTokenExpirationMinutes { get; init; } = 5;
}
