using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListPermissions;

public sealed record Response(IReadOnlyList<PermissionItem> Items) : IQueryResponse;

public sealed record PermissionItem(string Code, string Description);
