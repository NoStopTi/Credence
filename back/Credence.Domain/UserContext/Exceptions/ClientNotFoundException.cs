using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class ClientNotFoundException(string message) : DomainException(message);
