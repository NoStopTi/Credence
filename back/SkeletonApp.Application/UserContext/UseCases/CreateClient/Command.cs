using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateClient;

public sealed record Command(string Name, IReadOnlyList<string> PermissionCodes) : ICommand<Response>;
