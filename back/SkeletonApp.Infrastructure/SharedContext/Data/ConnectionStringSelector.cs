// Source: ai.library/csharp/db/ConnectionStringSelector.cs v1.0
// ConnectionStringSelector.cs — manual, explicit choice of the database environment (DEV / HOM / PRO).
//
// What it does: reads "<APP>-<ENV>" from the environment variable (first) or from configuration (dev fallback:
//   appsettings / launchSettings) and copies it to configurationKey. Never infers the environment.
// Parameters:   appName (e.g. "ORDERS-API"), environment ("DEV", "HOM" or "PRO"), configurationKey.
// Usage:        builder.UseConnectionString("ORDERS-API", "DEV", "ConnectionStrings:Default");
//               var cs = ConnectionStringSelector.Resolve(configuration, "ORDERS-API", "DEV");  // design-time factory
// Errors:       ArgumentException (unknown environment), InvalidOperationException (variable missing, names it).
// Version:      1.0 — 2026-12-13 (generalized from a per-project extension).

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace SkeletonApp.Infrastructure.SharedContext.Data;

public static class ConnectionStringSelector
{
    private static readonly string[] Environments = ["DEV", "HOM", "PRO"];

    public static TBuilder UseConnectionString<TBuilder>(
        this TBuilder builder, string appName, string environment, string configurationKey)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Configuration[configurationKey] = Resolve(builder.Configuration, appName, environment);
        return builder;
    }

    public static string Resolve(IConfiguration configuration, string appName, string environment)
    {
        var selected = (environment ?? string.Empty).Trim().ToUpperInvariant();

        if (!Environments.Contains(selected))
            throw new ArgumentException(
                $"Unknown environment '{environment}'. Use {string.Join(", ", Environments)}.", nameof(environment));

        var variable = $"{appName}-{selected}";
        var connectionString = Environment.GetEnvironmentVariable(variable);

        if (string.IsNullOrWhiteSpace(connectionString))
            connectionString = configuration[variable];

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException($"Connection string variable '{variable}' is not set.");

        return connectionString;
    }
}
