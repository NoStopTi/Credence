using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.SetUserRoles;

/// <summary>
/// Define o conjunto completo de papéis do usuário. É a operação usada pela tela de edição;
/// os endpoints de atribuir/remover um papel isolado continuam existindo para ajustes pontuais.
/// </summary>
public sealed record Command(Guid UserId, IReadOnlyList<Guid> RoleIds, Guid RequestedByUserId) : ICommand<Response>;
