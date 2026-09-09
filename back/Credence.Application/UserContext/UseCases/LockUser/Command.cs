using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.LockUser;

public sealed record Command(Guid UserId, string Reason, Guid RequestedByUserId) : ICommand;
