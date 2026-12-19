using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RefreshToken;

public sealed record Command(string Token) : ICommand<Response>;
