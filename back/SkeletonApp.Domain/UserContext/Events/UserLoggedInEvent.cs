using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Domain.UserContext.Events;

public sealed record UserLoggedInEvent(Guid UserId, string Email) : IDomainEvent;
