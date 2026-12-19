using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.DeleteRole;

public sealed record Command(Guid RoleId) : ICommand;
