using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class InvalidTwoFactorSessionException(string message) : DomainException(message);
