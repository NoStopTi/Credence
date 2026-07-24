using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed record Response(string AccessToken, string TokenType, DateTime ExpiresAt) : ICommandResponse;
