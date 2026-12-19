using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.Login;

public sealed record UserToken(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public sealed record Response(
    Guid UserId,
    string Email,
    string Name,
    UserToken? Token,
    bool RequiresTwoFactor,
    string? TwoFactorTemporaryToken
) : ICommandResponse;
