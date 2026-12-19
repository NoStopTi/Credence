using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateProfile;

/// <summary>
/// Edição que o próprio usuário faz do seu cadastro. Só o nome: o e-mail é a credencial de
/// login e trocá-lo derruba a sessão e exige nova confirmação, então passa por um administrador
/// (ver UpdateUser).
/// </summary>
public sealed record Command(Guid UserId, string Name) : ICommand<Response>;
