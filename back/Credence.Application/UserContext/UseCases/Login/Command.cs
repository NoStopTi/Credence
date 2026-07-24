using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.Login;

public sealed record Command(string Email, string Password) : ICommand<Response>;
