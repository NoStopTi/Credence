using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class InvalidClientCredentialsException(string message) : DomainException(message);
