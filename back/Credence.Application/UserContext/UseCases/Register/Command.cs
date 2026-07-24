using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.Register;

public sealed record Command(string Name, string Email, string Password) : ICommand<Response>;
