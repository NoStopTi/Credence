using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.Register;

public sealed record Response(Guid UserId, string Email, string Name) : ICommandResponse;
