using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class TwoFactorNotEnabledException(string message) : DomainException(message);
