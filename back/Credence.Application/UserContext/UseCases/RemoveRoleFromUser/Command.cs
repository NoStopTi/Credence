using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.RemoveRoleFromUser;

public sealed record Command(Guid UserId, Guid RoleId, Guid RequestedByUserId) : ICommand;
