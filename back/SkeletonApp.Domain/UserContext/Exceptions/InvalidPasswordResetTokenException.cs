using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class InvalidPasswordResetTokenException(string message) : DomainException(message);
