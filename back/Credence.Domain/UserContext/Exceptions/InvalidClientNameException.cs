using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class InvalidClientNameException(string message) : DomainException(message);
