namespace SkeletonApp.Infrastructure.SharedContext.Data;

public static class DatabaseConst
{
    public const string AppName = "SKELETON-APP";
    public const string EnvironmentVariable = "DATABASE_ENVIRONMENT";
    public const string ConnectionName = "Default";
    public const string ConfigurationKey = "ConnectionStrings:" + ConnectionName;

    public const string EnvironmentMissingMessage =
        $"A variável {EnvironmentVariable} não está definida. Use DEV, HOM ou PRO.";

    public const string ConnectionStringMissingMessage =
        $"Connection string '{ConfigurationKey}' não configurada. Chame UseConnectionString antes de AddInfrastructure.";
}
