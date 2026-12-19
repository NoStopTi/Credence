using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateClient;

public sealed class Handler(
    IClientRepository clientRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new ClientNotFoundException(UserExceptionsConst.ClientNotFound);

        var permissions = await permissionRepository.FindByCodesAsync(request.PermissionCodes, cancellationToken);
        if (permissions.Count != request.PermissionCodes.Distinct().Count())
            throw new PermissionNotFoundException(UserExceptionsConst.PermissionNotFound);

        client.Rename(request.Name);
        client.SetPermissions(permissions);

        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            client.Id, client.ClientId, client.Name.Value, [.. client.Permissions.Select(p => p.Code)]));
    }
}
