using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.DisableTwoFactor;

public sealed record Command(Guid UserId, string Code) : ICommand;
