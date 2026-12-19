using SkeletonApp.Application.SharedContext.Mediator;
using SkeletonApp.Application.SharedContext.Results;

namespace SkeletonApp.Application.SharedContext.UseCases.Abstractions;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
    where TResponse : IQueryResponse;
