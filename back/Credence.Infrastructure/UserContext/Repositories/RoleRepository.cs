using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Entities;
using Credence.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace Credence.Infrastructure.UserContext.Repositories;

public sealed class RoleRepository(AppDbContext context) : IRoleRepository
{
    public async Task<Role?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        => await context.Roles.AnyAsync(r => r.Name == name, cancellationToken);

    public async Task AddAsync(Role role, CancellationToken cancellationToken = default)
        => await context.Roles.AddAsync(role, cancellationToken);

    public async Task<IReadOnlyList<Role>> ListAllAsync(CancellationToken cancellationToken = default)
        => await context.Roles
            .Include(r => r.Permissions)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);
}
