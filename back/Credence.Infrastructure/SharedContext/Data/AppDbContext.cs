using Credence.Application.SharedContext.DomainEvents;
using Credence.Domain.SharedContext.Entities;
using Credence.Domain.UserContext.Entities;
using Credence.Infrastructure.UserContext.Data;
using Microsoft.EntityFrameworkCore;

namespace Credence.Infrastructure.SharedContext.Data;

public class AppDbContext(
    IDomainEventDispatcher domainEventDispatcher,
    DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DependencyInjection).Assembly);
        PermissionSeed.Apply(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        await PublishDomainEventsAsync(cancellationToken);
        return result;
    }

    private async Task PublishDomainEventsAsync(CancellationToken cancellationToken)
    {
        var entities = ChangeTracker
            .Entries<Entity>()
            .Select(e => e.Entity)
            .ToList();

        var events = entities
            .SelectMany(e => e.GetDomainEvents)
            .ToList();

        entities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in events)
            await domainEventDispatcher.DispatchAsync(domainEvent, cancellationToken);
    }
}
