using Credence.Application.SharedContext.DomainEvents;
using Credence.Domain.SharedContext.Events.Abstractions;
using Credence.Infrastructure.SharedContext.Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Credence.Api;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // "dotnet ef" instantiates this factory directly, bypassing Program.cs,
        // so back/.env has to be loaded here too.
        Env.TraversePath().Load();

        var connectionString = Environment.GetEnvironmentVariable("prod-credence-cs")
            ?? Environment.GetEnvironmentVariable("dev-credence-cs")
            ?? Environment.GetEnvironmentVariable("homo-credence-cs")
            ?? throw new InvalidOperationException("Connection strings are not configured in the environment variables.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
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
