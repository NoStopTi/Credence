using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Application.SharedContext.DomainEvents;

public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
