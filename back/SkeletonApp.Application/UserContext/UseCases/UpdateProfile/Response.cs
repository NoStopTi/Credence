using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateProfile;

public sealed record Response(Guid UserId, string Name) : ICommandResponse;
