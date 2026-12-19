using SkeletonApp.Domain.UserContext.Entities;

namespace SkeletonApp.Application.UserContext.Repositories.Abstractions;

public interface IPermissionRepository
{
    Task<IReadOnlyList<Permission>> FindByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Permission>> ListAllAsync(CancellationToken cancellationToken = default);
}
