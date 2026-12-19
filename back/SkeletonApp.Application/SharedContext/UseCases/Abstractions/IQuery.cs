using SkeletonApp.Application.SharedContext.Mediator;
using SkeletonApp.Application.SharedContext.Results;

namespace SkeletonApp.Application.SharedContext.UseCases.Abstractions;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    where TResponse : IQueryResponse;
