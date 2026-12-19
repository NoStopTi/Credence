using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class SelfOperationNotAllowedException(string message) : DomainException(message);
