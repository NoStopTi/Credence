using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ResetUserPassword;

public sealed record Response(Guid UserId, string? GeneratedPassword, DateTime PasswordExpiresAt) : ICommandResponse;
