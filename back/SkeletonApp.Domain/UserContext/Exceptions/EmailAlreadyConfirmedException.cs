using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class EmailAlreadyConfirmedException(string message) : DomainException(message);
