using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.RequestPasswordReset;

public sealed record Command(string Email) : ICommand;
