using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class RoleNotFoundException(string message) : DomainException(message);
