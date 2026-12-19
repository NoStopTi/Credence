using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed class Handler(
    IClientRepository clientRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.FindByClientIdAsync(request.ClientId, cancellationToken)
            ?? throw new InvalidClientCredentialsException(UserExceptionsConst.InvalidClientCredentials);

        if (!passwordHasher.Verify(request.ClientSecret, client.SecretHash))
            throw new InvalidClientCredentialsException(UserExceptionsConst.InvalidClientCredentials);

        if (!client.IsActive)
            throw new ClientInactiveException(UserExceptionsConst.ClientInactive);

        var token = jwtService.GenerateForClient(client);

        return Result.Success(new Response(token.AccessToken, "Bearer", token.ExpiresAt));
    }
}
