using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ConfirmTwoFactor;

public sealed record Command(Guid UserId, string Secret, string Code) : ICommand;
