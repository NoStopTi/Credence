using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.DisableTwoFactor;

public sealed record Command(Guid UserId, string Code) : ICommand;
