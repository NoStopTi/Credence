using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class EmailNotConfirmedException(string message) : DomainException(message);
