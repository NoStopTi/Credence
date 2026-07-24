using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class ClientAlreadyExistsException(string message) : DomainException(message);
