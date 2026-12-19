using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RequestPasswordReset;

public sealed record Command(string Email) : ICommand;
