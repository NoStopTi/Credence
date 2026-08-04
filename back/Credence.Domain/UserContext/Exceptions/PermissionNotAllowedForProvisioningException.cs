using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class PermissionNotAllowedForProvisioningException(string message) : DomainException(message);
