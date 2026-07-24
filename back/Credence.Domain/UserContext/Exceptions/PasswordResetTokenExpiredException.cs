using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class PasswordResetTokenExpiredException(string message) : DomainException(message);
