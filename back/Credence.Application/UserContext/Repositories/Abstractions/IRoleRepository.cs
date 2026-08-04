using Credence.Domain.UserContext.Entities;

namespace Credence.Application.UserContext.Repositories.Abstractions;

public interface IRoleRepository
{
    Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Role role, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> ListAllAsync(CancellationToken cancellationToken = default);
}
