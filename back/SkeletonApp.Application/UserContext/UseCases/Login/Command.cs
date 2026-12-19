using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.Login;

public sealed record Command(string Email, string Password) : ICommand<Response>;
