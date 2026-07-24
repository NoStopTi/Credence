using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.UseCases.Login;

namespace Credence.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed record Response(
    Guid UserId,
    string Email,
    string Name,
    UserToken Token
) : ICommandResponse;
