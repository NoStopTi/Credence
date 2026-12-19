using SkeletonApp.Domain.UserContext.Entities;

namespace SkeletonApp.Application.UserContext.Repositories.Abstractions;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> FindByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<User?> FindByEmailConfirmationTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<User?> FindByPasswordResetTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Usado ao trocar o e-mail de um usuário: ignora o próprio registro na checagem de duplicidade.</summary>
    Task<bool> ExistsByEmailAsync(string email, Guid excludingUserId, CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Remove(User user);

    Task<(IReadOnlyList<User> Items, int TotalCount)> SearchAsync(
        string? search, Guid? roleId, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Quantos usuários ativos ainda teriam a permissão informada se <paramref name="excludingUserId"/>
    /// deixasse de tê-la. Base da trava que impede o sistema de ficar sem nenhum administrador.
    /// </summary>
    Task<int> CountActiveUsersWithPermissionAsync(
        string permissionCode, Guid excludingUserId, CancellationToken cancellationToken = default);
}
