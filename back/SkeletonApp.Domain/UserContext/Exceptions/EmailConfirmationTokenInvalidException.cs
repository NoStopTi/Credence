using SkeletonApp.Domain.SharedContext.Exceptions;

namespace SkeletonApp.Domain.UserContext.Exceptions;

public sealed class EmailConfirmationTokenInvalidException(string message) : DomainException(message);
