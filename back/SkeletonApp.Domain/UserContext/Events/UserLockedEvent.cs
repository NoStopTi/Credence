using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Domain.UserContext.Events;

public sealed record UserLockedEvent(Guid UserId, string Email, string Reason) : IDomainEvent;
