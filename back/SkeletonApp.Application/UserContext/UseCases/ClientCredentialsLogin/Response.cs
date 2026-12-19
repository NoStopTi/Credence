using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed record Response(string AccessToken, string TokenType, DateTime ExpiresAt) : ICommandResponse;
