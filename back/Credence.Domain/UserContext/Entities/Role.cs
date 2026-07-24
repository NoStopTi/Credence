using Credence.Domain.SharedContext.AggregateRoots.Abstractions;
using Credence.Domain.SharedContext.Entities;

namespace Credence.Domain.UserContext.Entities;

public sealed class Role : Entity, IAggregateRoot
{
    private readonly List<Permission> _permissions = [];

    private Role() : base(Guid.NewGuid()) { }

    private Role(Guid id, string name) : base(id) => Name = name;

    public string Name { get; private set; } = string.Empty;
    public IReadOnlyList<Permission> Permissions => _permissions.AsReadOnly();

    public static Role Create(string name) => new(Guid.NewGuid(), name);

    public void GrantPermission(Permission permission)
    {
        if (_permissions.Any(p => p.Id == permission.Id))
            return;

        _permissions.Add(permission);
    }

    public void RevokePermission(Permission permission) =>
        _permissions.RemoveAll(p => p.Id == permission.Id);
}
