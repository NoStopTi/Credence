using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.GetProfile;

/// <summary>Perfil do próprio usuário autenticado — o UserId vem do token, nunca do corpo da requisição.</summary>
public sealed record Query(Guid UserId) : IQuery<Response>;
