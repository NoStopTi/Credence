using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Domain.UserContext.Events;

public sealed record UserCreatedEvent(Guid UserId, string Email, string Name) : IDomainEvent;
