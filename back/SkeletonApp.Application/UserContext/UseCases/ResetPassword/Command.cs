using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ResetPassword;

public sealed record Command(string Token, string NewPassword) : ICommand;
