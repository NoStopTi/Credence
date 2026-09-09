using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.DeleteRole;

public sealed record Command(Guid RoleId) : ICommand;
