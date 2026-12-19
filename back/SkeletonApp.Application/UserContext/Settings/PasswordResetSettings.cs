namespace SkeletonApp.Application.UserContext.Settings;

public sealed class PasswordResetSettings
{
    public const string SectionName = "Authentication:PasswordReset";

    public int TokenExpirationMinutes { get; init; } = 30;
}
