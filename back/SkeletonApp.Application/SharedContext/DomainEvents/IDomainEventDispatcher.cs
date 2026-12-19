using SkeletonApp.Domain.SharedContext.Events.Abstractions;

namespace SkeletonApp.Application.SharedContext.DomainEvents;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
