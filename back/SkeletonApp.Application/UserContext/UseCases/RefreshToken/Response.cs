using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.UseCases.Login;

namespace SkeletonApp.Application.UserContext.UseCases.RefreshToken;

public sealed record Response(UserToken Token) : ICommandResponse;
