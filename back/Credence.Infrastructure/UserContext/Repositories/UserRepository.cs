using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Entities;
using Credence.Infrastructure.SharedContext.Data;
using Microsoft.EntityFrameworkCore;

namespace Credence.Infrastructure.UserContext.Repositories;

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

    public async Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.Roles).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken, cancellationToken);

    public async Task<User?> FindByEmailConfirmationTokenAsync(string token, CancellationToken cancellationToken = default)
        => await context.Users
            .FirstOrDefaultAsync(u => u.EmailConfirmationToken == token, cancellationToken);

    public async Task<User?> FindByPasswordResetTokenAsync(string token, CancellationToken cancellationToken = default)
        => await context.Users
            .FirstOrDefaultAsync(u => u.PasswordResetToken == token, cancellationToken);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users
            .AnyAsync(u => u.Email.Address == email.ToLowerInvariant(), cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        => await context.Users.AddAsync(user, cancellationToken);
}
