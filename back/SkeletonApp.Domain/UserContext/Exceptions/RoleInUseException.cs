using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class RoleInUseException(string message) : DomainException(message);
