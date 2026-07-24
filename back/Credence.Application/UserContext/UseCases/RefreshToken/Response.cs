using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.UseCases.Login;

namespace Credence.Application.UserContext.UseCases.RefreshToken;

public sealed record Response(UserToken Token) : ICommandResponse;
