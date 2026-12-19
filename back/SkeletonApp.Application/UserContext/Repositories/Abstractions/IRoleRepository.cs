using SkeletonApp.Domain.UserContext.Entities;

namespace SkeletonApp.Application.UserContext.Repositories.Abstractions;

public interface IRoleRepository
{
    Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> FindByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Guid excludingRoleId, CancellationToken cancellationToken = default);
    Task AddAsync(Role role, CancellationToken cancellationToken = default);
    void Remove(Role role);
    Task<IReadOnlyList<Role>> ListAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Quantos usuários têm este papel atribuído — usado para barrar a remoção de um papel em uso.</summary>
    Task<int> CountUsersAsync(Guid roleId, CancellationToken cancellationToken = default);
}
