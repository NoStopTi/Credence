using System.Security.Cryptography;
using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Entities;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.ProvisionClient;

public sealed class Handler(
    IClientRepository clientRepository,
    IPermissionRepository permissionRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var notAllowed = request.PermissionCodes.Except(PermissionsConst.ProvisionableByMachine).Any();
        if (notAllowed)
            throw new PermissionNotAllowedForProvisioningException(UserExceptionsConst.PermissionNotAllowedForProvisioning);

        var permissions = await permissionRepository.FindByCodesAsync(request.PermissionCodes, cancellationToken);
        if (permissions.Count != request.PermissionCodes.Distinct().Count())
            throw new PermissionNotFoundException(UserExceptionsConst.PermissionNotFound);

        var clientId = Guid.NewGuid().ToString("N");
        var clientSecret = GenerateSecureSecret();
        var secretHash = passwordHasher.Hash(clientSecret);

        var client = Client.Create(clientId, secretHash, request.Name);
        foreach (var permission in permissions)
            client.GrantPermission(permission);

        await clientRepository.AddAsync(client, cancellationToken);
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            client.Id, client.ClientId, clientSecret, client.Name,
            [.. client.Permissions.Select(p => p.Code)]));
    }

    private static string GenerateSecureSecret()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }
}
