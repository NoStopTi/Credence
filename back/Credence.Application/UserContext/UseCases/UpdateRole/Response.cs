using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.UpdateRole;

public sealed record Response(Guid RoleId, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
