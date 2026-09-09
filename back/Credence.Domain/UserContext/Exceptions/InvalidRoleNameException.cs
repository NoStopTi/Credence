using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class InvalidRoleNameException(string message) : DomainException(message);
