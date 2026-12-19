using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.GetRole;

/// <summary>
/// <paramref name="IsProtected"/> e <paramref name="AssignedUserCount"/> existem para a UI
/// desabilitar as ações que o backend recusaria: renomear/remover o papel de administrador
/// e remover um papel que ainda está atribuído a alguém.
/// </summary>
public sealed record Response(
    Guid Id,
    string Name,
    bool IsProtected,
    int AssignedUserCount,
    IReadOnlyList<RolePermissionDetail> Permissions) : IQueryResponse;

public sealed record RolePermissionDetail(string Code, string Description);
