using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed record Command(string ClientId, string ClientSecret) : ICommand<Response>;
