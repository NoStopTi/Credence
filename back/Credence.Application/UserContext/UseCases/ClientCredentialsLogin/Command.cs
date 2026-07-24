using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed record Command(string ClientId, string ClientSecret) : ICommand<Response>;
