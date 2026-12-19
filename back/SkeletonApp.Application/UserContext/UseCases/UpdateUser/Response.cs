using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateUser;

/// <summary>
/// <paramref name="EmailChanged"/> avisa a UI de que a sessão do usuário foi encerrada e de que
/// um novo link de confirmação foi enviado — a troca de e-mail é a única edição com esse efeito.
/// </summary>
public sealed record Response(Guid UserId, string Name, string Email, bool EmailChanged, bool IsEmailConfirmed) : ICommandResponse;
