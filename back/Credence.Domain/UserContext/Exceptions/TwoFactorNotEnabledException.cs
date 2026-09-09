using Credence.Domain.SharedContext.Exceptions;

namespace Credence.Domain.UserContext.Exceptions;

public sealed class TwoFactorNotEnabledException(string message) : DomainException(message);
