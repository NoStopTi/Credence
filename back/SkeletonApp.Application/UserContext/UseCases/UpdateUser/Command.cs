using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateUser;

public sealed record Command(Guid UserId, string Name, string Email) : ICommand<Response>;
