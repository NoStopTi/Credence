using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Domain.UserContext.Events;

public sealed record UserCreatedEvent(Guid UserId, string Email, string Name) : IDomainEvent;
