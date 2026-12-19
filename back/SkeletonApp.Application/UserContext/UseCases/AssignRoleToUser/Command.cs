using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.AssignRoleToUser;

public sealed record Command(Guid UserId, Guid RoleId) : ICommand;
