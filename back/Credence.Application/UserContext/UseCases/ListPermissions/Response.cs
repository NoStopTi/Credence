using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListPermissions;

public sealed record Response(IReadOnlyList<PermissionItem> Items) : IQueryResponse;

/// <summary>
/// <paramref name="Group"/> é o prefixo do código antes do ponto (employees, machines, sales...).
/// Vem pronto do backend para que a tela de papéis agrupe as permissões sem ter de recortar a
/// string do lado do cliente — o formato do código é uma regra do backend, não da UI.
/// </summary>
public sealed record PermissionItem(string Code, string Description, string Group);
