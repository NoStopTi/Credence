namespace SkeletonApp.Application.UserContext.Settings;

/// <summary>System identity. The values live only in configuration (section "App").</summary>
public sealed class AppIdentitySettings
{
    public const string SectionName = "App";

    public string Name { get; init; } = string.Empty;
    public string PublicUrl { get; init; } = string.Empty;
}
