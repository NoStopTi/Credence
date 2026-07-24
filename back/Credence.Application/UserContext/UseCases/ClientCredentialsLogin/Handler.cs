using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.ClientCredentialsLogin;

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
