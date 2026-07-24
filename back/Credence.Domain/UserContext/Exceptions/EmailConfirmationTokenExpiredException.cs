using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class EmailConfirmationTokenExpiredException(string message) : DomainException(message);
