using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class InvalidTwoFactorCodeException(string message) : DomainException(message);
