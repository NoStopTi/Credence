using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateUser;

/// <summary>
/// <paramref name="GeneratedPassword"/> só vem preenchida quando o administrador não informou
/// uma senha: é a única vez que ela trafega em texto puro, já que o banco guarda apenas o hash.
/// </summary>
public sealed record Response(
    Guid UserId,
    string Name,
    string Email,
    bool IsEmailConfirmed,
    string? GeneratedPassword,
    IReadOnlyList<string> RoleNames) : ICommandResponse;
