using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RotateClientSecret;

/// <summary>
/// Gera um novo secret para um client existente, mantendo ClientId e permissões. É a resposta a
/// um secret vazado sem ter de recriar o client e reconfigurar tudo que depende do ClientId.
/// </summary>
public sealed record Command(Guid Id) : ICommand<Response>;
