using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ConfirmEmail;

public sealed record Command(string Token) : ICommand;
