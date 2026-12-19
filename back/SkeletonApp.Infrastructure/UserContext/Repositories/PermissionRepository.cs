using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace SkeletonApp.Infrastructure.UserContext.Repositories;

public sealed class PermissionRepository(AppDbContext context) : IPermissionRepository
{
    public async Task<IReadOnlyList<Permission>> FindByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
        => await context.Permissions
            .Where(p => codes.Contains(p.Code))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Permission>> ListAllAsync(CancellationToken cancellationToken = default)
        => await context.Permissions
            .OrderBy(p => p.Code)
            .ToListAsync(cancellationToken);
}
