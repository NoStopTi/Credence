namespace SkeletonApp.Application.UserContext.Services.Abstractions;

public sealed record TwoFactorSetup(string Secret, string QrCodeUri);

public interface ITwoFactorService
{
    TwoFactorSetup GenerateSetup(string email, string issuer);
    bool ValidateCode(string secret, string code);
    string GenerateTemporaryToken();
}
