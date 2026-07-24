using System.Text.RegularExpressions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Credence.Domain.SharedContext.ValueObjects;

namespace Credence.Domain.UserContext.ValueObjects;

public sealed record Email : ValueObject
{
    private Email(string address) => Address = address;

    public string Address { get; }

    public static Email Create(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new InvalidEmailException(UserExceptionsConst.EmailNullOrEmpty);

        if (!Regex.IsMatch(address, UserConst.Email.Pattern))
            throw new InvalidEmailException(UserExceptionsConst.EmailInvalid);

        return new Email(address.ToLowerInvariant());
    }

    public static implicit operator string(Email email) => email.Address;

    public override string ToString() => Address;
}
