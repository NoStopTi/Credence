using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListRoles;

public sealed record Response(IReadOnlyList<RoleItem> Items) : IQueryResponse;

public sealed record RoleItem(Guid Id, string Name, IReadOnlyList<string> PermissionCodes);
