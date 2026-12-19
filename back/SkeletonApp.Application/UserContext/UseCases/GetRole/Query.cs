using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.GetRole;

public sealed record Query(Guid RoleId) : IQuery<Response>;
