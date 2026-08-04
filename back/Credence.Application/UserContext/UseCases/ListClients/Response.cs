using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListClients;

public sealed record Response(IReadOnlyList<ClientItem> Items) : IQueryResponse;

public sealed record ClientItem(
    Guid Id,
    string ClientId,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<string> PermissionCodes);
