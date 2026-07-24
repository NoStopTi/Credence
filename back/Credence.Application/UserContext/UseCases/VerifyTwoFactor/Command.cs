using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed record Command(Guid UserId, string TemporaryToken, string Code) : ICommand<Response>;
