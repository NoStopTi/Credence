using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ResetPassword;

public sealed record Command(string Token, string NewPassword) : ICommand;
