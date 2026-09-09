using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class ProtectedRoleException(string message) : DomainException(message);
