using SkeletonApp.Domain.SharedContext.AggregateRoots.Abstractions;
using SkeletonApp.Domain.SharedContext.Entities;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.UserContext.Entities;

public sealed class Role : Entity, IAggregateRoot
{
    private readonly List<Permission> _permissions = [];

    private Role() : base(Guid.NewGuid()) { }

    private Role(Guid id, RoleName name) : base(id) => Name = name;

    public RoleName Name { get; private set; } = null!;
    public IReadOnlyList<Permission> Permissions => _permissions.AsReadOnly();

    public static Role Create(string name) => new(Guid.NewGuid(), RoleName.Create(name));

    /// <summary>Renomeia o papel. A validação vive em <see cref="RoleName"/>.</summary>
    public void Rename(string name) => Name = RoleName.Create(name);

    public void GrantPermission(Permission permission)
    {
        if (_permissions.Any(p => p.Id == permission.Id))
            return;

        _permissions.Add(permission);
    }

    public void RevokePermission(Permission permission) =>
        _permissions.RemoveAll(p => p.Id == permission.Id);

    /// <summary>
    /// Substitui todo o conjunto de permissões de uma vez — é o que a tela de edição de papel
    /// envia: o estado final desejado, e não um diff calculado no cliente.
    /// </summary>
    public void SetPermissions(IEnumerable<Permission> permissions)
    {
        _permissions.Clear();

        foreach (var permission in permissions)
            GrantPermission(permission);
    }
}
