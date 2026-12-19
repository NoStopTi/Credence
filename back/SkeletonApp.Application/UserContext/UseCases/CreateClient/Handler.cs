using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateClient;

public sealed class Handler(
    IClientRepository clientRepository,
    IPermissionRepository permissionRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.FindByCodesAsync(request.PermissionCodes, cancellationToken);
        if (permissions.Count != request.PermissionCodes.Distinct().Count())
            throw new PermissionNotFoundException(UserExceptionsConst.PermissionNotFound);

        var clientId = Guid.NewGuid().ToString("N");
        var clientSecret = SecureTokenGenerator.Generate();
        var secretHash = passwordHasher.Hash(clientSecret);

        var client = Client.Create(clientId, secretHash, request.Name);
        foreach (var permission in permissions)
            client.GrantPermission(permission);

        await clientRepository.AddAsync(client, cancellationToken);
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            client.Id, client.ClientId, clientSecret, client.Name.Value,
            [.. client.Permissions.Select(p => p.Code)]));
    }
}
