using SkeletonApp.Domain.SharedContext.AggregateRoots.Abstractions;
using SkeletonApp.Domain.SharedContext.Entities;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.UserContext.Entities;

/// <summary>
/// Credencial machine-to-machine (ex.: um serviço ou agente que chama a API sem um usuário).
/// Não representa um usuário humano — autentica via ClientId/secret (grant_type=client_credentials),
/// não via e-mail/senha.
/// </summary>
public sealed class Client : Entity, IAggregateRoot
{
    private readonly List<Permission> _permissions = [];

    private Client() : base(Guid.NewGuid()) { }

    private Client(Guid id, string clientId, string secretHash, ClientName name) : base(id)
    {
        ClientId = clientId;
        SecretHash = secretHash;
        Name = name;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public string ClientId { get; private set; } = string.Empty;
    public string SecretHash { get; private set; } = string.Empty;
    public ClientName Name { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<Permission> Permissions => _permissions.AsReadOnly();

    public static Client Create(string clientId, string secretHash, string name) =>
        new(Guid.NewGuid(), clientId, secretHash, ClientName.Create(name));

    /// <summary>Renomeia o client. A validação vive em <see cref="ClientName"/>.</summary>
    public void Rename(string name) => Name = ClientName.Create(name);

    public void GrantPermission(Permission permission)
    {
        if (_permissions.Any(p => p.Id == permission.Id))
            return;

        _permissions.Add(permission);
    }

    public void RevokePermission(Permission permission) =>
        _permissions.RemoveAll(p => p.Id == permission.Id);

    /// <summary>Substitui todo o conjunto de permissões concedidas ao client.</summary>
    public void SetPermissions(IEnumerable<Permission> permissions)
    {
        _permissions.Clear();

        foreach (var permission in permissions)
            GrantPermission(permission);
    }

    /// <summary>
    /// Troca o segredo do client sem recriá-lo: o ClientId e as permissões concedidas
    /// permanecem, então quem depende deste client só precisa atualizar o segredo.
    /// Só o hash é guardado — o segredo em texto puro nunca volta ao banco.
    /// </summary>
    public void RotateSecret(string secretHash) => SecretHash = secretHash;

    public void Revoke() => IsActive = false;

    public void Reactivate() => IsActive = true;
}
