using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateClient;

public sealed record Response(Guid Id, string ClientId, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
