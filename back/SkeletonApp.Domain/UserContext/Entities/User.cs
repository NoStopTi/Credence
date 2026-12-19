using SkeletonApp.Domain.SharedContext.AggregateRoots.Abstractions;
using SkeletonApp.Domain.SharedContext.Entities;
using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Enums;
using SkeletonApp.Domain.UserContext.Events;
using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.UserContext.Entities;

public sealed class User : Entity, IAggregateRoot
{
    private readonly List<Role> _roles = [];

    private User() : base(Guid.NewGuid()) { }

    private User(Guid id, UserName name, Email email, string passwordHash, DateTime passwordExpiresAt)
        : base(id)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Status = UserStatus.Active;
        PasswordExpiresAt = passwordExpiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public UserName Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserStatus Status { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsManuallyLocked { get; private set; }
    public string? LockReason { get; private set; }
    public bool TwoFactorEnabled { get; private set; }
    public EncryptedValue? TwoFactorSecret { get; private set; }
    public string? TwoFactorTemporaryToken { get; private set; }
    public DateTime? TwoFactorTemporaryTokenExpiresAt { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiresAt { get; private set; }
    public bool IsEmailConfirmed { get; private set; }
    public string? EmailConfirmationToken { get; private set; }
    public DateTime? EmailConfirmationTokenExpiresAt { get; private set; }
    public string? PasswordResetToken { get; private set; }
    public DateTime? PasswordResetTokenExpiresAt { get; private set; }
    public DateTime PasswordExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public IReadOnlyList<Role> Roles => _roles.AsReadOnly();

    public static User Create(string name, Email email, string passwordHash, DateTime passwordExpiresAt)
    {
        var userName = UserName.Create(name);
        var user = new User(Guid.NewGuid(), userName, email, passwordHash, passwordExpiresAt);
        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, email.Address, userName.Value));
        return user;
    }

    /// <summary>Altera o nome de exibição. A validação vive em <see cref="UserName"/>.</summary>
    public void Rename(string name) => Name = UserName.Create(name);

    /// <summary>
    /// Troca o e-mail de acesso. Como o e-mail é a credencial de login, a confirmação é
    /// invalidada: o novo endereço precisa ser confirmado antes do próximo login, e a sessão
    /// aberta com o endereço anterior deixa de valer.
    /// </summary>
    public void ChangeEmail(Email email)
    {
        if (Email == email)
            return;

        Email = email;
        IsEmailConfirmed = false;
        EmailConfirmationToken = null;
        EmailConfirmationTokenExpiresAt = null;
        RevokeRefreshToken();
    }

    /// <summary>
    /// Confirma o e-mail sem exigir o link enviado por e-mail. Só deve ser usado por um
    /// administrador, para destravar um usuário cuja caixa de entrada está inacessível.
    /// </summary>
    public void ConfirmEmailAdministratively()
    {
        if (IsEmailConfirmed)
            throw new EmailAlreadyConfirmedException(UserExceptionsConst.EmailAlreadyConfirmed);

        IsEmailConfirmed = true;
        EmailConfirmationToken = null;
        EmailConfirmationTokenExpiresAt = null;
    }

    public void RecordFailedLogin(int maxAttempts, int lockoutDurationMinutes)
    {
        FailedLoginAttempts++;

        if (FailedLoginAttempts < maxAttempts)
            return;

        Status = UserStatus.TemporarilyLocked;
        LockedUntil = DateTime.UtcNow.AddMinutes(lockoutDurationMinutes);
        LockReason = UserExceptionsConst.TooManyFailedAttempts;
        RaiseDomainEvent(new UserLockedEvent(Id, Email.Address, LockReason));
    }

    public void RecordSuccessfulLogin()
    {
        FailedLoginAttempts = 0;
        LastLoginAt = DateTime.UtcNow;

        if (Status == UserStatus.TemporarilyLocked)
        {
            Status = UserStatus.Active;
            LockedUntil = null;
            LockReason = null;
        }

        RaiseDomainEvent(new UserLoggedInEvent(Id, Email.Address));
    }

    /// <summary>
    /// Bloqueio manual por um administrador. Revoga também o refresh token: sem isso o
    /// usuário bloqueado continuaria renovando o access token e navegando normalmente
    /// até o token corrente expirar.
    /// </summary>
    public void Lock(string reason)
    {
        Status = UserStatus.PermanentlyLocked;
        IsManuallyLocked = true;
        LockReason = reason;
        RevokeRefreshToken();
        RaiseDomainEvent(new UserLockedEvent(Id, Email.Address, reason));
    }

    public void Unlock()
    {
        Status = UserStatus.Active;
        IsManuallyLocked = false;
        FailedLoginAttempts = 0;
        LockedUntil = null;
        LockReason = null;
    }

    public void ChangePassword(string newPasswordHash, DateTime newExpiresAt)
    {
        PasswordHash = newPasswordHash;
        PasswordExpiresAt = newExpiresAt;
        FailedLoginAttempts = 0;
        PasswordResetToken = null;
        PasswordResetTokenExpiresAt = null;
        RefreshToken = null;
        RefreshTokenExpiresAt = null;
    }

    public void RequestEmailConfirmation(string token, DateTime expiresAt)
    {
        EmailConfirmationToken = TokenHasher.Sha256Hex(token);
        EmailConfirmationTokenExpiresAt = expiresAt;
    }

    public void ConfirmEmail(string tokenProvided)
    {
        if (!MatchesStoredHash(EmailConfirmationToken, tokenProvided))
            throw new EmailConfirmationTokenInvalidException(UserExceptionsConst.EmailConfirmationTokenInvalid);

        if (EmailConfirmationTokenExpiresAt is null || EmailConfirmationTokenExpiresAt < DateTime.UtcNow)
            throw new EmailConfirmationTokenExpiredException(UserExceptionsConst.EmailConfirmationTokenExpired);

        IsEmailConfirmed = true;
        EmailConfirmationToken = null;
        EmailConfirmationTokenExpiresAt = null;
    }

    public void RequestPasswordReset(string token, DateTime expiresAt)
    {
        PasswordResetToken = TokenHasher.Sha256Hex(token);
        PasswordResetTokenExpiresAt = expiresAt;
        RaiseDomainEvent(new PasswordResetRequestedEvent(Id, Email.Address, token));
    }

    public void CompletePasswordReset(string tokenProvided, string newPasswordHash, DateTime newPasswordExpiresAt)
    {
        if (!MatchesStoredHash(PasswordResetToken, tokenProvided))
            throw new InvalidPasswordResetTokenException(UserExceptionsConst.PasswordResetTokenInvalid);

        if (PasswordResetTokenExpiresAt is null || PasswordResetTokenExpiresAt < DateTime.UtcNow)
            throw new PasswordResetTokenExpiredException(UserExceptionsConst.PasswordResetTokenExpired);

        PasswordHash = newPasswordHash;
        PasswordExpiresAt = newPasswordExpiresAt;
        PasswordResetToken = null;
        PasswordResetTokenExpiresAt = null;
        FailedLoginAttempts = 0;

        if (Status == UserStatus.TemporarilyLocked)
        {
            Status = UserStatus.Active;
            LockedUntil = null;
            LockReason = null;
        }
    }

    public void EnableTwoFactor(string secret, IEncryptionKeyProvider keys)
    {
        TwoFactorSecret = EncryptedValue.Create(secret, keys);
        TwoFactorEnabled = true;
    }

    public void DisableTwoFactor()
    {
        TwoFactorSecret = null;
        TwoFactorEnabled = false;
        TwoFactorTemporaryToken = null;
        TwoFactorTemporaryTokenExpiresAt = null;
    }

    public void SetTwoFactorTemporaryToken(string token, DateTime expiresAt)
    {
        TwoFactorTemporaryToken = TokenHasher.Sha256Hex(token);
        TwoFactorTemporaryTokenExpiresAt = expiresAt;
    }

    public void ClearTwoFactorTemporaryToken()
    {
        TwoFactorTemporaryToken = null;
        TwoFactorTemporaryTokenExpiresAt = null;
    }

    public void SetRefreshToken(string token, DateTime expiresAt)
    {
        RefreshToken = TokenHasher.Sha256Hex(token);
        RefreshTokenExpiresAt = expiresAt;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiresAt = null;
    }

    public bool IsLocked(DateTime utcNow) =>
        Status == UserStatus.PermanentlyLocked ||
        (Status == UserStatus.TemporarilyLocked && LockedUntil > utcNow);

    public bool IsTemporaryLockExpired(DateTime utcNow) =>
        Status == UserStatus.TemporarilyLocked && LockedUntil <= utcNow;

    public bool IsPasswordExpired(DateTime utcNow) => PasswordExpiresAt < utcNow;

    public bool IsTwoFactorTemporaryTokenValid(string token, DateTime utcNow) =>
        MatchesStoredHash(TwoFactorTemporaryToken, token) &&
        TwoFactorTemporaryTokenExpiresAt > utcNow;

    /// <summary>Lookup tokens are stored only as a hash; the holder keeps the original.</summary>
    private static bool MatchesStoredHash(string? storedHash, string? tokenProvided) =>
        storedHash is not null
        && !string.IsNullOrEmpty(tokenProvided)
        && storedHash == TokenHasher.Sha256Hex(tokenProvided);

    public void AssignRole(Role role)
    {
        if (_roles.Any(r => r.Id == role.Id))
            return;

        _roles.Add(role);
    }

    public void RemoveRole(Role role) => _roles.RemoveAll(r => r.Id == role.Id);

    /// <summary>
    /// Substitui todo o conjunto de papéis de uma vez. É o que a tela de edição de usuário
    /// precisa: enviar o estado final desejado, em vez de uma sequência de assign/remove que
    /// deixaria o usuário em um estado intermediário caso uma das chamadas falhasse.
    /// </summary>
    public void SetRoles(IEnumerable<Role> roles)
    {
        _roles.Clear();

        foreach (var role in roles)
            AssignRole(role);
    }

    /// <summary>Permissões efetivas: a união das permissões de todos os papéis do usuário.</summary>
    public IReadOnlyList<string> EffectivePermissionCodes() =>
        [.. _roles.SelectMany(role => role.Permissions).Select(permission => permission.Code).Distinct().Order()];

    public bool HasPermission(string permissionCode) =>
        _roles.Any(role => role.Permissions.Any(permission => permission.Code == permissionCode));
}
