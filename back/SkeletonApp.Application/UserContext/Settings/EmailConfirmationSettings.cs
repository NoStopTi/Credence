namespace SkeletonApp.Application.UserContext.Settings;

public sealed class EmailConfirmationSettings
{
    public const string SectionName = "Authentication:EmailConfirmation";

    public int TokenExpirationMinutes { get; init; } = 60;
}
