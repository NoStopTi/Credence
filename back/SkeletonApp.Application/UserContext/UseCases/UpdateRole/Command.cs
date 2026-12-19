using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateRole;

/// <summary>Renomeia o papel e substitui o conjunto completo das suas permissões.</summary>
public sealed record Command(Guid RoleId, string Name, IReadOnlyList<string> PermissionCodes) : ICommand<Response>;
