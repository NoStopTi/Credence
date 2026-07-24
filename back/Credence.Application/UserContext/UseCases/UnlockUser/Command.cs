using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.UnlockUser;

public sealed record Command(Guid UserId) : ICommand;
