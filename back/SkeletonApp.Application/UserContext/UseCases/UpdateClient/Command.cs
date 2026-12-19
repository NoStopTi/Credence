using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateClient;

/// <summary>Renomeia o client e substitui o conjunto completo das suas permissões. O secret não é tocado.</summary>
public sealed record Command(Guid Id, string Name, IReadOnlyList<string> PermissionCodes) : ICommand<Response>;
