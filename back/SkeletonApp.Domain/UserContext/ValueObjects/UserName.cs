using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Domain.UserContext.ValueObjects;

/// <summary>
/// Nome de exibição de um <see cref="Entities.User"/>. Concentra a validação de
/// obrigatoriedade e comprimento antes exposta como string primitiva na entidade.
/// </summary>
public sealed class UserName : IEquatable<UserName>
{
    public string Value { get; }

    private UserName(string value) => Value = value;

    public static UserName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidUserNameException(UserExceptionsConst.NameRequired);

        var trimmed = value.Trim();

        if (trimmed.Length < UserConst.Name.MinLength)
            throw new InvalidUserNameException(string.Format(UserExceptionsConst.NameTooShort, UserConst.Name.MinLength));

        if (trimmed.Length > UserConst.Name.MaxLength)
            throw new InvalidUserNameException(string.Format(UserExceptionsConst.NameTooLong, UserConst.Name.MaxLength));

        return new UserName(trimmed);
    }

    public override string ToString() => Value;
    public bool Equals(UserName? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as UserName);
    public override int GetHashCode() => Value.GetHashCode();
}
