using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmUserEmail;

/// <summary>Confirmação manual pelo administrador, sem passar pelo link enviado por e-mail.</summary>
public sealed record Command(Guid UserId) : ICommand;
