using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.LockUser;

public sealed record Command(Guid UserId, string Reason, Guid RequestedByUserId) : ICommand;
