using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ConfirmUserEmail;

/// <summary>Confirmação manual pelo administrador, sem passar pelo link enviado por e-mail.</summary>
public sealed record Command(Guid UserId) : ICommand;
