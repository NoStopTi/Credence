using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateRole;

public sealed record Response(Guid RoleId, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
