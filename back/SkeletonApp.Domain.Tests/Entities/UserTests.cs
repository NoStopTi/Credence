using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Enums;
using SkeletonApp.Domain.UserContext.Events;
using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.Tests.Entities;

public class UserTests
{
    private static User CreateUser() =>
        User.Create("Jane Doe", Email.Create("jane@example.com"), "hashed-password", DateTime.UtcNow.AddDays(90));

    [Fact]
    public void Create_RaisesUserCreatedEvent_AndStartsActive()
    {
        var user = CreateUser();

        Assert.Equal(UserStatus.Active, user.Status);
        Assert.Equal(0, user.FailedLoginAttempts);
        Assert.False(user.IsManuallyLocked);
        Assert.Single(user.GetDomainEvents);
        Assert.IsType<UserCreatedEvent>(user.GetDomainEvents[0]);
    }

    [Fact]
    public void RecordFailedLogin_BelowThreshold_DoesNotLock()
    {
        var user = CreateUser();

        user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);

        Assert.Equal(1, user.FailedLoginAttempts);
        Assert.Equal(UserStatus.Active, user.Status);
        Assert.False(user.IsLocked(DateTime.UtcNow));
    }

    [Fact]
    public void RecordFailedLogin_ReachingThreshold_LocksTemporarily()
    {
        var user = CreateUser();

        for (var i = 0; i < 5; i++)
            user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);

        Assert.Equal(UserStatus.TemporarilyLocked, user.Status);
        Assert.True(user.IsLocked(DateTime.UtcNow));
        Assert.False(user.IsManuallyLocked);
        Assert.Contains(user.GetDomainEvents, e => e is UserLockedEvent);
    }

    [Fact]
    public void IsLocked_AfterLockoutWindowExpires_ReportsExpiredNotLocked()
    {
        var user = CreateUser();
        for (var i = 0; i < 5; i++)
            user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);

        var afterWindow = DateTime.UtcNow.AddMinutes(31);

        Assert.False(user.IsLocked(afterWindow));
        Assert.True(user.IsTemporaryLockExpired(afterWindow));
    }

    [Fact]
    public void RecordSuccessfulLogin_ResetsAttemptsAndClearsTemporaryLock()
    {
        var user = CreateUser();
        user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);
        user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);

        user.RecordSuccessfulLogin();

        Assert.Equal(0, user.FailedLoginAttempts);
        Assert.Equal(UserStatus.Active, user.Status);
        Assert.NotNull(user.LastLoginAt);
    }

    [Fact]
    public void Lock_IsManual_SurvivesUnlockAttemptViaTemporaryExpiry()
    {
        var user = CreateUser();

        user.Lock("Fraude suspeita");

        Assert.Equal(UserStatus.PermanentlyLocked, user.Status);
        Assert.True(user.IsManuallyLocked);
        Assert.True(user.IsLocked(DateTime.UtcNow.AddYears(1)));
    }

    [Fact]
    public void Unlock_ClearsManualLockAndFailedAttempts()
    {
        var user = CreateUser();
        user.Lock("Fraude suspeita");

        user.Unlock();

        Assert.Equal(UserStatus.Active, user.Status);
        Assert.False(user.IsManuallyLocked);
        Assert.Equal(0, user.FailedLoginAttempts);
        Assert.False(user.IsLocked(DateTime.UtcNow));
    }

    [Fact]
    public void ConfirmEmail_WithValidToken_MarksConfirmedAndClearsToken()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation("valid-token", DateTime.UtcNow.AddMinutes(60));

        user.ConfirmEmail("valid-token");

        Assert.True(user.IsEmailConfirmed);
    }

    [Fact]
    public void ConfirmEmail_WithWrongToken_Throws()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation("valid-token", DateTime.UtcNow.AddMinutes(60));

        Assert.Throws<EmailConfirmationTokenInvalidException>(() => user.ConfirmEmail("wrong-token"));
    }

    [Fact]
    public void ConfirmEmail_WithExpiredToken_Throws()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation("valid-token", DateTime.UtcNow.AddMinutes(-1));

        Assert.Throws<EmailConfirmationTokenExpiredException>(() => user.ConfirmEmail("valid-token"));
    }

    [Fact]
    public void CompletePasswordReset_WithValidToken_UpdatesPasswordAndClearsLock()
    {
        var user = CreateUser();
        user.RequestPasswordReset("reset-token", DateTime.UtcNow.AddMinutes(30));
        user.RecordFailedLogin(maxAttempts: 5, lockoutDurationMinutes: 30);

        user.CompletePasswordReset("reset-token", "new-hash", DateTime.UtcNow.AddDays(90));

        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Equal(0, user.FailedLoginAttempts);
    }

    [Fact]
    public void CompletePasswordReset_WithExpiredToken_Throws()
    {
        var user = CreateUser();
        user.RequestPasswordReset("reset-token", DateTime.UtcNow.AddMinutes(-1));

        Assert.Throws<PasswordResetTokenExpiredException>(
            () => user.CompletePasswordReset("reset-token", "new-hash", DateTime.UtcNow.AddDays(90)));
    }

    [Fact]
    public void AssignRole_Twice_DoesNotDuplicate()
    {
        var user = CreateUser();
        var role = Role.Create("Support");

        user.AssignRole(role);
        user.AssignRole(role);

        Assert.Single(user.Roles);
    }

    [Fact]
    public void RemoveRole_NotAssigned_IsNoOp()
    {
        var user = CreateUser();
        var role = Role.Create("Support");

        user.RemoveRole(role);

        Assert.Empty(user.Roles);
    }

    [Fact]
    public void IsTwoFactorTemporaryTokenValid_AfterExpiry_ReturnsFalse()
    {
        var user = CreateUser();
        user.SetTwoFactorTemporaryToken("temp-token", DateTime.UtcNow.AddMinutes(-1));

        Assert.False(user.IsTwoFactorTemporaryTokenValid("temp-token", DateTime.UtcNow));
    }
}
