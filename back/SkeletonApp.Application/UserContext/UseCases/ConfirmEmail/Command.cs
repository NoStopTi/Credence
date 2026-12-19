using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmEmail;

public sealed record Command(string Token) : ICommand;
