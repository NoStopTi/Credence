using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.RotateClientSecret;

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
