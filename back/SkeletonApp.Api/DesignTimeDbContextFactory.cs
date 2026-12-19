using SkeletonApp.Application.SharedContext.DomainEvents;
using SkeletonApp.Domain.SharedContext.Events.Abstractions;
using SkeletonApp.Infrastructure.SharedContext.Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SkeletonApp.Api;

/// <summary>
/// Usado apenas por "dotnet ef". Fixa a versão do servidor em vez de detectá-la, para que gerar
/// uma migration não exija um servidor no ar.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignTimeConnectionString = "Server=localhost;Database=design_time;User=root;Password=";
    private const string DefaultServerVersion = "8.0.36";
    private const string ServerVersionVariable = "MYSQL_SERVER_VERSION";

    public AppDbContext CreateDbContext(string[] args)
    {
        // "dotnet ef" instantiates this factory directly, bypassing Program.cs,
        // so the .env file has to be loaded here too.
        Env.TraversePath().Load();

        var configuration = new ConfigurationBuilder().AddEnvironmentVariables().Build();
        var databaseEnvironment = configuration[DatabaseConst.EnvironmentVariable];

        var connectionString = string.IsNullOrWhiteSpace(databaseEnvironment)
            ? DesignTimeConnectionString
            : ConnectionStringSelector.Resolve(configuration, DatabaseConst.AppName, databaseEnvironment);

        var serverVersion = Environment.GetEnvironmentVariable(ServerVersionVariable) ?? DefaultServerVersion;

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, new MySqlServerVersion(new Version(serverVersion)),
                mysql => mysql.MigrationsAssembly("SkeletonApp.Infrastructure"))
            .Options;

        return new AppDbContext(new NoOpDomainEventDispatcher(), options);
    }

    private sealed class NoOpDomainEventDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
