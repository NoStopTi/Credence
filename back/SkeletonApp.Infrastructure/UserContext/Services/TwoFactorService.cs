using System.Security.Cryptography;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using OtpNet;

namespace SkeletonApp.Infrastructure.UserContext.Services;

public sealed class TwoFactorService : ITwoFactorService
{
    public TwoFactorSetup GenerateSetup(string email, string issuer)
    {
        var secretBytes = KeyGeneration.GenerateRandomKey(20);
        var secret = Base32Encoding.ToString(secretBytes);
        var encodedIssuer = Uri.EscapeDataString(issuer);
        var encodedEmail = Uri.EscapeDataString(email);
        var qrCodeUri = $"otpauth://totp/{encodedIssuer}:{encodedEmail}?secret={secret}&issuer={encodedIssuer}&algorithm=SHA1&digits=6&period=30";

        return new TwoFactorSetup(secret, qrCodeUri);
    }

    public bool ValidateCode(string secret, string code)
    {
        var secretBytes = Base32Encoding.ToBytes(secret);
        var totp = new Totp(secretBytes);
        return totp.VerifyTotp(code, out _, VerificationWindow.RfcSpecifiedNetworkDelay);
    }

    public string GenerateTemporaryToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }
}
