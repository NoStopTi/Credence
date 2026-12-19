using System.Security.Cryptography;
using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.ValueObjects;
using SkeletonApp.Infrastructure.UserContext.Services;
using SkeletonApp.Infrastructure.UserContext.Settings;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Domain.Tests.Security;

public class StoredSecretsTests
{
    private const string RawToken = "raw-token-delivered-to-the-user";

    private static User CreateUser() =>
        User.Create("Maria Silva", Email.Create("maria@example.com"), "password-hash", DateTime.UtcNow.AddDays(30));

    [Fact]
    public void LookupTokens_AreStoredAsHash()
    {
        var user = CreateUser();
        var expiresAt = DateTime.UtcNow.AddMinutes(5);

        user.RequestEmailConfirmation(RawToken, expiresAt);
        user.RequestPasswordReset(RawToken, expiresAt);
        user.SetRefreshToken(RawToken, expiresAt);
        user.SetTwoFactorTemporaryToken(RawToken, expiresAt);

        var hash = TokenHasher.Sha256Hex(RawToken);
        Assert.NotEqual(RawToken, hash);
        Assert.Equal(hash, user.EmailConfirmationToken);
        Assert.Equal(hash, user.PasswordResetToken);
        Assert.Equal(hash, user.RefreshToken);
        Assert.Equal(hash, user.TwoFactorTemporaryToken);
        Assert.True(user.IsTwoFactorTemporaryTokenValid(RawToken, DateTime.UtcNow));
        Assert.False(user.IsTwoFactorTemporaryTokenValid(hash, DateTime.UtcNow));
    }

    [Fact]
    public void ConfirmEmail_AcceptsTheOriginalToken()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation(RawToken, DateTime.UtcNow.AddMinutes(5));

        user.ConfirmEmail(RawToken);

        Assert.True(user.IsEmailConfirmed);
    }

    [Fact]
    public void TwoFactorSecret_RoundTripsAndRejectsAnotherKey()
    {
        const string secret = "JBSWY3DPEHPK3PXP";
        var keys = new FixedKeyProvider(1);
        var user = CreateUser();

        user.EnableTwoFactor(secret, keys);

        Assert.DoesNotContain(secret, user.TwoFactorSecret!.Value);
        var stored = EncryptedValue.FromStored(user.TwoFactorSecret.Value);
        Assert.Equal(secret, stored.Decrypt(keys));
        Assert.ThrowsAny<CryptographicException>(() => stored.Decrypt(new FixedKeyProvider(2)));
    }

    [Fact]
    public void RefreshToken_UsesTheConfiguredNumberOfDays()
    {
        const int days = 3;
        var jwtService = new JwtService(Options.Create(new JwtSettings
        {
            SecretKey = new string('k', 32),
            RefreshTokenExpirationDays = days
        }));

        var token = jwtService.Generate(CreateUser());

        var expected = DateTime.UtcNow.AddDays(days);
        Assert.InRange(token.RefreshTokenExpiresAt, expected.AddMinutes(-1), expected.AddMinutes(1));
    }

    private sealed class FixedKeyProvider(byte fill) : IEncryptionKeyProvider
    {
        public byte[] GetKey() => [.. Enumerable.Repeat(fill, EncryptedValue.KeyLength)];
    }
}
