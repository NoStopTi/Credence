using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;

namespace Credence.Application.UserContext.UseCases.Login;

public sealed record UserToken(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public sealed record Response(
    Guid UserId,
    string Email,
    string Name,
    UserToken? Token,
    bool RequiresTwoFactor,
    string? TwoFactorTemporaryToken
) : ICommandResponse;
