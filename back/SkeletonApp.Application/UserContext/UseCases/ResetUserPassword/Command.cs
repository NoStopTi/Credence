using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ResetUserPassword;

/// <summary>
/// Redefinição de senha feita por um administrador, sem o link enviado por e-mail — o caminho
/// para destravar quem perdeu o acesso à própria caixa de entrada.
/// </summary>
/// <param name="NewPassword">Nulo ou vazio faz o sistema gerar uma senha temporária.</param>
/// <param name="RequireChangeOnNextLogin">
/// Marca a senha como já expirada, obrigando o usuário a definir uma nova no próximo login.
/// </param>
public sealed record Command(
    Guid UserId,
    string? NewPassword,
    bool RequireChangeOnNextLogin) : ICommand<Response>;
