using SkeletonApp.Domain.UserContext.Entities;

namespace SkeletonApp.Application.UserContext.Repositories.Abstractions;

public interface IClientRepository
{
    Task<Client?> FindByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
    Task<Client?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
    Task AddAsync(Client client, CancellationToken cancellationToken = default);
    void Remove(Client client);
    Task<IReadOnlyList<Client>> ListAllAsync(CancellationToken cancellationToken = default);
}
