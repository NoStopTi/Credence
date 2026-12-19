using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Enums;
using SkeletonApp.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace SkeletonApp.Infrastructure.UserContext.Repositories;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.Roles).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.Email.Address == email.ToLowerInvariant(), cancellationToken);

    public async Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.Roles).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    // Only hashes are stored, so the parameter is hashed before the search. An empty token finds
    // nobody: comparing with null would match any user that has no token at all.
    public async Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(refreshToken))
            return null;

        var hash = TokenHasher.Sha256Hex(refreshToken);

        return await context.Users
            .Include(u => u.Roles).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.RefreshToken == hash, cancellationToken);
    }

    public async Task<User?> FindByEmailConfirmationTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(token))
            return null;

        var hash = TokenHasher.Sha256Hex(token);

        return await context.Users
            .FirstOrDefaultAsync(u => u.EmailConfirmationToken == hash, cancellationToken);
    }

    public async Task<User?> FindByPasswordResetTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(token))
            return null;

        var hash = TokenHasher.Sha256Hex(token);

        return await context.Users
            .FirstOrDefaultAsync(u => u.PasswordResetToken == hash, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users
            .AnyAsync(u => u.Email.Address == email.ToLowerInvariant(), cancellationToken);

    public async Task<bool> ExistsByEmailAsync(string email, Guid excludingUserId, CancellationToken cancellationToken = default)
        => await context.Users
            .AnyAsync(u => u.Id != excludingUserId && u.Email.Address == email.ToLowerInvariant(), cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        => await context.Users.AddAsync(user, cancellationToken);

    public void Remove(User user) => context.Users.Remove(user);

    public async Task<(IReadOnlyList<User> Items, int TotalCount)> SearchAsync(
        string? search, Guid? roleId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = PostgresTextSearch.ContainsPattern(search.Trim());
            query = query.Where(u =>
                EF.Functions.Like(PostgresTextSearch.Fold(u.Name.Value), PostgresTextSearch.Fold(pattern), PostgresTextSearch.LikeEscape)
                || EF.Functions.Like(PostgresTextSearch.Fold(u.Email.Address), PostgresTextSearch.Fold(pattern), PostgresTextSearch.LikeEscape));
        }

        if (roleId is not null)
            query = query.Where(u => u.Roles.Any(r => r.Id == roleId));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(u => u.Roles)
            .OrderBy(u => u.Name.Value)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<int> CountActiveUsersWithPermissionAsync(
        string permissionCode, Guid excludingUserId, CancellationToken cancellationToken = default)
        => await context.Users
            .Where(u => u.Id != excludingUserId
                && u.Status == UserStatus.Active
                && u.Roles.Any(r => r.Permissions.Any(p => p.Code == permissionCode)))
            .CountAsync(cancellationToken);
}
