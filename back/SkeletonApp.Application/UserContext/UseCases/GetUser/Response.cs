using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.GetUser;

/// <summary>
/// Detalhe administrativo de um usuário. Diferente do item da listagem, traz também as
/// permissões efetivas (a união das permissões de todos os papéis) — é o que a tela de
/// edição mostra para explicar o que aquele usuário consegue fazer.
/// </summary>
public sealed record Response(
    Guid Id,
    string Name,
    string Email,
    string Status,
    bool IsManuallyLocked,
    string? LockReason,
    DateTime? LockedUntil,
    int FailedLoginAttempts,
    bool TwoFactorEnabled,
    bool IsEmailConfirmed,
    DateTime PasswordExpiresAt,
    bool IsPasswordExpired,
    bool HasActiveSession,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    IReadOnlyList<UserRoleDetail> Roles,
    IReadOnlyList<string> EffectivePermissionCodes) : IQueryResponse;

public sealed record UserRoleDetail(Guid Id, string Name, IReadOnlyList<string> PermissionCodes);
