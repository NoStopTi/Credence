using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.SetupTwoFactor;

public sealed record Query(Guid UserId) : IQuery<Response>;
