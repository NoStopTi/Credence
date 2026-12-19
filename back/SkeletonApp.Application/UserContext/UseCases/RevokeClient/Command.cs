using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RevokeClient;

public sealed record Command(Guid ClientId) : ICommand;
