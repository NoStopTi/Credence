using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Domain.UserContext.Events;

public sealed record UserLockedEvent(Guid UserId, string Email, string Reason) : IDomainEvent;
