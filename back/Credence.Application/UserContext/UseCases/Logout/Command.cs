using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.Logout;

/// <summary>
/// Encerra a sessão do lado do servidor. Sem isso, o "sair" do frontend apenas descartava os
/// tokens no navegador e o refresh token seguia válido até expirar.
/// </summary>
public sealed record Command(Guid UserId) : ICommand;
