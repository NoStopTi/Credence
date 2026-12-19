using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class EmailConfirmationTokenExpiredException(string message) : DomainException(message);
