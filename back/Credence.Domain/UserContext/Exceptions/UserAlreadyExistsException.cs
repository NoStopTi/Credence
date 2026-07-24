using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class UserAlreadyExistsException(string message) : DomainException(message);
