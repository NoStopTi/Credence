using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed record Command(Guid UserId, string TemporaryToken, string Code) : ICommand<Response>;
