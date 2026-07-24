using Credence.Application.SharedContext.Mediator;
using Credence.Application.SharedContext.Results;

namespace Credence.Application.SharedContext.UseCases.Abstractions;

public interface ICommand : IRequest<Result>;

public interface ICommand<TCommandResponse> : IRequest<Result<TCommandResponse>>
    where TCommandResponse : ICommandResponse;
