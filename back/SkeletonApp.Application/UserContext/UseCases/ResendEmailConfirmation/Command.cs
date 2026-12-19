using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ResendEmailConfirmation;

public sealed record Command(Guid UserId) : ICommand;
