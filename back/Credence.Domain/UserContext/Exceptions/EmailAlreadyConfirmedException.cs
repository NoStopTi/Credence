using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class EmailAlreadyConfirmedException(string message) : DomainException(message);
