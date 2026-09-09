using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.DeleteUser;

/// <param name="RequestedByUserId">
/// Quem está executando a remoção. Serve às travas de segurança: um administrador não remove a
/// própria conta, nem a última conta que ainda detém a permissão de administração.
/// </param>
public sealed record Command(Guid UserId, Guid RequestedByUserId) : ICommand;
