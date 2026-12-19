using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RevokeUserSessions;

/// <summary>
/// Derruba a sessão do usuário revogando seu refresh token. O access token corrente continua
/// válido até expirar — é o comportamento normal de um JWT sem lista de revogação, e o motivo
/// pelo qual o tempo de vida do access token é curto.
/// </summary>
public sealed record Command(Guid UserId) : ICommand;
