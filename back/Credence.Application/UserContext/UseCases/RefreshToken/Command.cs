using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.RefreshToken;

public sealed record Command(string Token) : ICommand<Response>;
