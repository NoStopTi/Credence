using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Domain.UserContext.ValueObjects;

/// <summary>
/// Nome de um <see cref="Entities.Role"/>. Prefixado com "Role" porque
/// <see cref="UserName"/> já ocupa o nome de campo genérico neste namespace.
/// </summary>
public sealed class RoleName : IEquatable<RoleName>
{
    public string Value { get; }

    private RoleName(string value) => Value = value;

    public static RoleName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidRoleNameException(UserExceptionsConst.RoleNameRequired);

        var trimmed = value.Trim();

        if (trimmed.Length < UserConst.RoleName.MinLength)
            throw new InvalidRoleNameException(string.Format(UserExceptionsConst.RoleNameTooShort, UserConst.RoleName.MinLength));

        if (trimmed.Length > UserConst.RoleName.MaxLength)
            throw new InvalidRoleNameException(string.Format(UserExceptionsConst.RoleNameTooLong, UserConst.RoleName.MaxLength));

        return new RoleName(trimmed);
    }

    public override string ToString() => Value;
    public bool Equals(RoleName? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as RoleName);
    public override int GetHashCode() => Value.GetHashCode();
}
