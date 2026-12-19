using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Domain.UserContext.ValueObjects;

/// <summary>
/// Nome legível de um <see cref="Entities.Client"/> machine-to-machine
/// (ex.: "Integração de relatórios").
/// </summary>
public sealed class ClientName : IEquatable<ClientName>
{
    public string Value { get; }

    private ClientName(string value) => Value = value;

    public static ClientName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidClientNameException(UserExceptionsConst.ClientNameRequired);

        var trimmed = value.Trim();

        if (trimmed.Length < UserConst.ClientName.MinLength)
            throw new InvalidClientNameException(string.Format(UserExceptionsConst.ClientNameTooShort, UserConst.ClientName.MinLength));

        if (trimmed.Length > UserConst.ClientName.MaxLength)
            throw new InvalidClientNameException(string.Format(UserExceptionsConst.ClientNameTooLong, UserConst.ClientName.MaxLength));

        return new ClientName(trimmed);
    }

    public override string ToString() => Value;
    public bool Equals(ClientName? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as ClientName);
    public override int GetHashCode() => Value.GetHashCode();
}
