using Credence.Domain.SharedContext.AggregateRoots.Abstractions;

namespace Credence.Application.SharedContext.Repositories.Abstractions;

public interface IRepository<TAggregateRoot>
    where TAggregateRoot : IAggregateRoot;
