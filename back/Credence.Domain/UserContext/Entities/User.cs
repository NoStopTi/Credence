using Credence.Domain.SharedContext.AggregateRoots.Abstractions;
using Credence.Domain.SharedContext.Entities;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Enums;
using Credence.Domain.UserContext.Events;
using Credence.Domain.UserContext.Exceptions;
using Credence.Domain.UserContext.ValueObjects;

namespace Credence.Domain.UserContext.Entities;

public sealed class User : Entity, IAggregateRoot
{
    private readonly List<Role> _roles = [];

    private User() : base(Guid.NewGuid()) { }

    private User(Guid id, string name, Email email, string passwordHash, DateTime passwordExpiresAt)
        : base(id)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Status = UserStatus.Active;
        PasswordExpiresAt = passwordExpiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserStatus Status { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public bool IsManuallyLocked { get; private set; }
    public string? LockReason { get; private set; }
    public bool TwoFactorEnabled { get; private set; }
    public string? TwoFactorSecret { get; private set; }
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
        var user = new User(Guid.NewGuid(), name, email, passwordHash, passwordExpiresAt);
        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, email.Address, name));
        return user;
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

    public void Lock(string reason)
    {
        Status = UserStatus.PermanentlyLocked;
        IsManuallyLocked = true;
        LockReason = reason;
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
        RefreshToken = null;
        RefreshTokenExpiresAt = null;
    }

    public void RequestEmailConfirmation(string token, DateTime expiresAt)
    {
        EmailConfirmationToken = token;
        EmailConfirmationTokenExpiresAt = expiresAt;
    }

    public void ConfirmEmail(string tokenProvided)
    {
        if (EmailConfirmationToken is null || EmailConfirmationToken != tokenProvided)
            throw new EmailConfirmationTokenInvalidException(UserExceptionsConst.EmailConfirmationTokenInvalid);

        if (EmailConfirmationTokenExpiresAt is null || EmailConfirmationTokenExpiresAt < DateTime.UtcNow)
            throw new EmailConfirmationTokenExpiredException(UserExceptionsConst.EmailConfirmationTokenExpired);

        IsEmailConfirmed = true;
        EmailConfirmationToken = null;
        EmailConfirmationTokenExpiresAt = null;
    }

    public void RequestPasswordReset(string token, DateTime expiresAt)
    {
        PasswordResetToken = token;
        PasswordResetTokenExpiresAt = expiresAt;
        RaiseDomainEvent(new PasswordResetRequestedEvent(Id, Email.Address, token));
    }

    public void CompletePasswordReset(string tokenProvided, string newPasswordHash, DateTime newPasswordExpiresAt)
    {
        if (PasswordResetToken is null || PasswordResetToken != tokenProvided)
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

    public void EnableTwoFactor(string secret)
    {
        TwoFactorSecret = secret;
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
        TwoFactorTemporaryToken = token;
        TwoFactorTemporaryTokenExpiresAt = expiresAt;
    }

    public void ClearTwoFactorTemporaryToken()
    {
        TwoFactorTemporaryToken = null;
        TwoFactorTemporaryTokenExpiresAt = null;
    }

    public void SetRefreshToken(string token, DateTime expiresAt)
    {
        RefreshToken = token;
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
        TwoFactorTemporaryToken == token &&
        TwoFactorTemporaryTokenExpiresAt > utcNow;

    public void AssignRole(Role role)
    {
        if (_roles.Any(r => r.Id == role.Id))
            return;

        _roles.Add(role);
    }

    public void RemoveRole(Role role) => _roles.RemoveAll(r => r.Id == role.Id);
}
