using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Domain.UserContext.Events;

public sealed record PasswordResetRequestedEvent(Guid UserId, string Email, string ResetToken) : IDomainEvent;
