using Credence.Application.SharedContext.Mediator;
using Credence.Application.SharedContext.Results;

namespace Credence.Application.SharedContext.UseCases.Abstractions;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    where TResponse : IQueryResponse;
