using Credence.Domain.SharedContext.Events.Abstractions;

namespace Credence.Application.SharedContext.DomainEvents;

public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
