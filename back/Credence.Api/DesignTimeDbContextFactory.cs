using Credence.Application.SharedContext.DomainEvents;
using Credence.Domain.SharedContext.Events.Abstractions;
using Credence.Infrastructure.SharedContext.Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Credence.Api;

/// <summary>
/// Usado apenas por "dotnet ef". Fixa a versão do servidor em vez de detectá-la, para que gerar
/// ou aplicar uma migration não exija que a connection string de maior prioridade esteja no ar —
/// mesmo padrão de CustomerEmployeeAC.Api.DesignTimeDbContextFactory.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignTimeConnectionString = "Server=localhost;Database=design_time;User=root;Password=";
    private const string DefaultServerVersion = "8.0.36";
    private const string ServerVersionVariable = "credence__server__version";

    public AppDbContext CreateDbContext(string[] args)
    {
        // "dotnet ef" instantiates this factory directly, bypassing Program.cs,
        // so back/.env has to be loaded here too.
        Env.TraversePath().Load();

        var connectionString = Environment.GetEnvironmentVariable("prod-credence-cs")
            ?? Environment.GetEnvironmentVariable("dev-credence-cs")
            ?? Environment.GetEnvironmentVariable("homo-credence-cs")
            ?? DesignTimeConnectionString;

        var serverVersion = Environment.GetEnvironmentVariable(ServerVersionVariable) ?? DefaultServerVersion;

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, new MySqlServerVersion(new Version(serverVersion)),
                mysql => mysql.MigrationsAssembly("Credence.Infrastructure"))
            .Options;

        return new AppDbContext(new NoOpDomainEventDispatcher(), options);
    }

    private sealed class NoOpDomainEventDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
