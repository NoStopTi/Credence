using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.GetProfile;

public sealed record Response(
    Guid Id,
    string Name,
    string Email,
    bool IsEmailConfirmed,
    bool TwoFactorEnabled,
    DateTime PasswordExpiresAt,
    bool IsPasswordExpired,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    IReadOnlyList<string> RoleNames,
    IReadOnlyList<string> PermissionCodes) : IQueryResponse;
