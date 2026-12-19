using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ReactivateClient;

public sealed record Command(Guid ClientId) : ICommand;
