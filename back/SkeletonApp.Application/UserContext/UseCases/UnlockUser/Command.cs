using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UnlockUser;

public sealed record Command(Guid UserId) : ICommand;
