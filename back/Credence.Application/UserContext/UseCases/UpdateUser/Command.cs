using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.UpdateUser;

public sealed record Command(Guid UserId, string Name, string Email) : ICommand<Response>;
