using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class InvalidCurrentPasswordException(string message) : DomainException(message);
