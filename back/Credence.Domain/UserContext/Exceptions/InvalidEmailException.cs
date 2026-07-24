using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class InvalidEmailException(string message) : DomainException(message);
