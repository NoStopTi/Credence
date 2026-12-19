using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class PasswordResetTokenExpiredException(string message) : DomainException(message);
