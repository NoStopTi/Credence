using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.GetProfile;

/// <summary>Perfil do próprio usuário autenticado — o UserId vem do token, nunca do corpo da requisição.</summary>
public sealed record Query(Guid UserId) : IQuery<Response>;
