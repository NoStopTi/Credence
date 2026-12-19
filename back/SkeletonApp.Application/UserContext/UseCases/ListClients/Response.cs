using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ListClients;

public sealed record Response(IReadOnlyList<ClientItem> Items) : IQueryResponse;

public sealed record ClientItem(
    Guid Id,
    string ClientId,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<string> PermissionCodes);
