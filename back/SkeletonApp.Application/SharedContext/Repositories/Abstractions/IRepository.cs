using SkeletonApp.Domain.SharedContext.AggregateRoots.Abstractions;

namespace SkeletonApp.Application.SharedContext.Repositories.Abstractions;

public interface IRepository<TAggregateRoot>
    where TAggregateRoot : IAggregateRoot;
