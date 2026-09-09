using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.Security;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.RotateClientSecret;

public sealed class Handler(
    IClientRepository clientRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new ClientNotFoundException(UserExceptionsConst.ClientNotFound);

        var clientSecret = SecureTokenGenerator.Generate();
        client.RotateSecret(passwordHasher.Hash(clientSecret));

        await unitOfWork.CommitAsync();

        return Result.Success(new Response(client.Id, client.ClientId, clientSecret, client.Name.Value));
    }
}
