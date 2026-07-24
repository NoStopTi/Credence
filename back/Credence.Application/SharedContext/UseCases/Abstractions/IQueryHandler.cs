using Credence.Application.SharedContext.Mediator;
using Credence.Application.SharedContext.Results;

namespace Credence.Application.SharedContext.UseCases.Abstractions;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
    where TResponse : IQueryResponse;
