using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ListUsers;

public sealed record Response(
    IReadOnlyList<UserItem> Items,
    int TotalCount,
    int Page,
    int PageSize) : IQueryResponse;

public sealed record UserItem(
    Guid Id,
    string Name,
    string Email,
    string Status,
    bool IsManuallyLocked,
    string? LockReason,
    bool TwoFactorEnabled,
    bool IsEmailConfirmed,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    IReadOnlyList<UserRoleItem> Roles);

public sealed record UserRoleItem(Guid Id, string Name);
