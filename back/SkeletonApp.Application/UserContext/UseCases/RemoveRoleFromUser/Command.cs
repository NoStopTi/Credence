using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RemoveRoleFromUser;

public sealed record Command(Guid UserId, Guid RoleId, Guid RequestedByUserId) : ICommand;
