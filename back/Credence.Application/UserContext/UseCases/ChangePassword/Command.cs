using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ChangePassword;

/// <summary>Troca de senha pelo próprio usuário, exigindo a senha atual como prova de posse da conta.</summary>
public sealed record Command(Guid UserId, string CurrentPassword, string NewPassword) : ICommand;
