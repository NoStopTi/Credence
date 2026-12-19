namespace SkeletonApp.Application.UserContext.Settings;

public sealed class LoginPolicySettings
{
    public const string SectionName = "Authentication:LoginPolicy";

    public int MaxFailedAttempts { get; init; } = 5;
    public int LockoutDurationMinutes { get; init; } = 30;
    public int PasswordExpirationDays { get; init; } = 90;
}
