using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.DisableUserTwoFactor;

/// <summary>
/// Desativação do 2FA por um administrador, sem exigir um código válido — o caminho de
/// recuperação de quem perdeu o aplicativo autenticador.
/// </summary>
public sealed record Command(Guid UserId) : ICommand;
