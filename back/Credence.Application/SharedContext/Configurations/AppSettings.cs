
namespace Credence.Application.SharedContext.Configurations;

public class AppSettings
{
    // public static string ConnectionStringKey { get; private set; } = string.Empty;
    public static string ConnectionStringValue { get; private set; } = string.Empty;
    public static void SetConnectionString(string value)
    {
        ConnectionStringValue = value;
    }

}