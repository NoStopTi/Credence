using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.DeleteClient;

/// <summary>
/// Remoção definitiva de um client. Para tirar o acesso mantendo o histórico, prefira revogar
/// (RevokeClient) — a remoção existe para limpar credenciais de máquinas desativadas.
/// </summary>
public sealed record Command(Guid Id) : ICommand;
