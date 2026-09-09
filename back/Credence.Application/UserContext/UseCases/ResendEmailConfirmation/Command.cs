using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ResendEmailConfirmation;

public sealed record Command(Guid UserId) : ICommand;
