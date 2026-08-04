using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.ReactivateClient;

public sealed class Handler(
    IClientRepository clientRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.FindByIdAsync(request.ClientId, cancellationToken)
            ?? throw new ClientNotFoundException(UserExceptionsConst.ClientNotFound);

        client.Reactivate();
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
