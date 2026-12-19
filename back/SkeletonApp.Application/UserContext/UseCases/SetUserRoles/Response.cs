using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.SetUserRoles;

public sealed record Response(
    Guid UserId,
    IReadOnlyList<RoleAssignment> Roles,
    IReadOnlyList<string> EffectivePermissionCodes) : ICommandResponse;

public sealed record RoleAssignment(Guid Id, string Name);
