using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace SkeletonApp.Infrastructure.UserContext.Repositories;

public sealed class RoleRepository(AppDbContext context) : IRoleRepository
{
    public async Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Role>> FindByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        => await context.Roles
            .Include(r => r.Permissions)
            .Where(r => ids.Contains(r.Id))
            .ToListAsync(cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        => await context.Roles.AnyAsync(r => r.Name.Value == name, cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, Guid excludingRoleId, CancellationToken cancellationToken = default)
        => await context.Roles.AnyAsync(r => r.Id != excludingRoleId && r.Name.Value == name, cancellationToken);

    public async Task AddAsync(Role role, CancellationToken cancellationToken = default)
        => await context.Roles.AddAsync(role, cancellationToken);

    public void Remove(Role role) => context.Roles.Remove(role);

    public async Task<IReadOnlyList<Role>> ListAllAsync(CancellationToken cancellationToken = default)
        => await context.Roles
            .Include(r => r.Permissions)
            .OrderBy(r => r.Name.Value)
            .ToListAsync(cancellationToken);

    /// <summary>
    /// A tabela de vínculo IAM_user_roles não tem entidade própria (é um join implícito do EF),
    /// então a contagem sai de Users em vez de um DbSet dedicado.
    /// </summary>
    public async Task<int> CountUsersAsync(Guid roleId, CancellationToken cancellationToken = default)
        => await context.Users.CountAsync(u => u.Roles.Any(r => r.Id == roleId), cancellationToken);
}
