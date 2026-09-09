using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListClients;

public sealed class Handler(IClientRepository clientRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var clients = await clientRepository.ListAllAsync(cancellationToken);

        var items = clients
            .Select(c => new ClientItem(
                c.Id, c.ClientId, c.Name.Value, c.IsActive, c.CreatedAt, [.. c.Permissions.Select(p => p.Code)]))
            .ToList();

        return Result.Success(new Response(items));
    }
}
