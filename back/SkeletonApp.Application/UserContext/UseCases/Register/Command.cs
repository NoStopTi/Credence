using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.Register;

public sealed record Command(string Name, string Email, string Password) : ICommand<Response>;
