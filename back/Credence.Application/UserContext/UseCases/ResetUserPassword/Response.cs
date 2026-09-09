using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ResetUserPassword;

public sealed record Response(Guid UserId, string? GeneratedPassword, DateTime PasswordExpiresAt) : ICommandResponse;
