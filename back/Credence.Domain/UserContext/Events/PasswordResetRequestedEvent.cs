using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Domain.UserContext.Events;

public sealed record PasswordResetRequestedEvent(Guid UserId, string Email, string ResetToken) : IDomainEvent;
