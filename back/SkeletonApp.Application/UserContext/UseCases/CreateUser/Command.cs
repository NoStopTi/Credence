using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateUser;

/// <summary>
/// Criação de usuário por um administrador — o caminho paralelo ao cadastro público de
/// <see cref="Register"/>. Diferenças: os papéis já vêm definidos, a senha pode ser gerada
/// pelo sistema, e o administrador pode dispensar a confirmação de e-mail.
/// </summary>
/// <param name="Password">Nulo ou vazio faz o sistema gerar uma senha temporária e devolvê-la na resposta.</param>
/// <param name="ConfirmEmail">Marca o e-mail como confirmado sem enviar o link de confirmação.</param>
public sealed record Command(
    string Name,
    string Email,
    string? Password,
    bool ConfirmEmail,
    IReadOnlyList<Guid> RoleIds) : ICommand<Response>;
