using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Domain.UserContext.Events;

public sealed record UserLoggedInEvent(Guid UserId, string Email) : IDomainEvent;
