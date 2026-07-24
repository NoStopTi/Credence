using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.AssignRoleToUser;

public sealed record Command(Guid UserId, Guid RoleId) : ICommand;
