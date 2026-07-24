using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class EmailConfirmationTokenInvalidException(string message) : DomainException(message);
