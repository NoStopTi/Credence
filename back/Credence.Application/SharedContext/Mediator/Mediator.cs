using Microsoft.Extensions.DependencyInjection;

namespace Credence.Application.SharedContext.Mediator;

public sealed class Mediator(IServiceProvider serviceProvider) : ISender
{
    public async Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var handler = serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse));
        var behaviors = serviceProvider.GetServices(behaviorType).Reverse().ToList();

        RequestHandlerDelegate<TResponse> pipeline = () =>
        {
            var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.Handle))!;
            return (Task<TResponse>)method.Invoke(handler, [request, cancellationToken])!;
        };

        foreach (var behavior in behaviors)
        {
            var captured = behavior;
            var next = pipeline;
            pipeline = () =>
            {
                var method = behaviorType.GetMethod(nameof(IPipelineBehavior<IRequest<TResponse>, TResponse>.Handle))!;
                return (Task<TResponse>)method.Invoke(captured, [request, next, cancellationToken])!;
            };
        }

        return await pipeline();
    }
}
