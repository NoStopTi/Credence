using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Application.SharedContext.DomainEvents;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
