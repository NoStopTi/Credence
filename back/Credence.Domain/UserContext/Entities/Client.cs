using Credence.Domain.SharedContext.AggregateRoots.Abstractions;
using Credence.Domain.SharedContext.Entities;

namespace Credence.Domain.UserContext.Entities;

/// <summary>
/// Credencial machine-to-machine (ex.: um agente Conductor.Ws instalado numa máquina).
/// Não representa um usuário humano — autentica via ClientId/secret (grant_type=client_credentials),
/// não via e-mail/senha.
/// </summary>
public sealed class Client : Entity, IAggregateRoot
{
    private readonly List<Permission> _permissions = [];

    private Client() : base(Guid.NewGuid()) { }

    private Client(Guid id, string clientId, string secretHash, string name) : base(id)
    {
        ClientId = clientId;
        SecretHash = secretHash;
        Name = name;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public string ClientId { get; private set; } = string.Empty;
    public string SecretHash { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<Permission> Permissions => _permissions.AsReadOnly();

    public static Client Create(string clientId, string secretHash, string name) =>
        new(Guid.NewGuid(), clientId, secretHash, name);

    public void GrantPermission(Permission permission)
    {
        if (_permissions.Any(p => p.Id == permission.Id))
            return;

        _permissions.Add(permission);
    }

    public void Revoke() => IsActive = false;

    public void Reactivate() => IsActive = true;
}
