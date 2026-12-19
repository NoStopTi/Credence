using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.UseCases.Login;

namespace SkeletonApp.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed record Response(
    Guid UserId,
    string Email,
    string Name,
    UserToken Token
) : ICommandResponse;
