using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmTwoFactor;

public sealed record Command(Guid UserId, string Secret, string Code) : ICommand;
