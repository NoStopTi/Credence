using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class PermissionNotFoundException(string message) : DomainException(message);
