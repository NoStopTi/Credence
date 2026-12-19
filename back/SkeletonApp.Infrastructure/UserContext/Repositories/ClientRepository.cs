using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace SkeletonApp.Infrastructure.UserContext.Repositories;

public sealed class ClientRepository(AppDbContext context) : IClientRepository
{
    public async Task<Client?> FindByClientIdAsync(string clientId, CancellationToken cancellationToken = default)
        => await context.Clients
            .Include(c => c.Permissions)
            .FirstOrDefaultAsync(c => c.ClientId == clientId, cancellationToken);

    public async Task<Client?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Clients
            .Include(c => c.Permissions)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken cancellationToken = default)
        => await context.Clients.AnyAsync(c => c.ClientId == clientId, cancellationToken);

    public async Task AddAsync(Client client, CancellationToken cancellationToken = default)
        => await context.Clients.AddAsync(client, cancellationToken);

    public void Remove(Client client) => context.Clients.Remove(client);

    public async Task<IReadOnlyList<Client>> ListAllAsync(CancellationToken cancellationToken = default)
        => await context.Clients
            .Include(c => c.Permissions)
            .OrderBy(c => c.Name.Value)
            .ToListAsync(cancellationToken);
}
