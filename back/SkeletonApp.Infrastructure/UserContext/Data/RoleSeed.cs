using System.Security.Cryptography;
using System.Text;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Infrastructure.UserContext.Data;

/// <summary>
/// Semeia o papel "Administrator" com todas as permissões do catálogo (inclusive
/// <see cref="PermissionsConst.Identity.Admin"/>), usando os mesmos IDs determinísticos de
/// <see cref="PermissionSeed"/> nos vínculos role_permissions. Não semeia nenhum usuário —
/// atribuir este papel ao primeiro administrador é uma etapa manual, documentada no runbook
/// em docs/ARCHITECTURE.md.
/// </summary>
public static class RoleSeed
{
    public const string AdministratorRoleName = RoleConst.AdministratorName;

    public static readonly Guid AdministratorRoleId = DeterministicId($"role:{AdministratorRoleName}");

    public static object AdministratorRole { get; } = new { Id = AdministratorRoleId };

    /// <summary>
    /// Linha do owned type que guarda o nome do papel. Como <c>RoleName</c> divide a tabela com
    /// <c>Role</c> (table splitting), o HasData do owned type precisa informar explicitamente a
    /// chave estrangeira sombra que o EF Core cria para ele — daí o <c>RoleId</c> aqui.
    /// </summary>
    public static object AdministratorRoleNameData { get; } = new
    {
        RoleId = AdministratorRoleId,
        Value = AdministratorRoleName
    };

    public static IReadOnlyList<object> AdministratorRolePermissions { get; } =
    [
        .. PermissionsConst.All.Select(p => new
        {
            role_id = AdministratorRoleId,
            permission_id = PermissionSeed.DeterministicId(p.Code)
        })
    ];

    private static Guid DeterministicId(string key)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(key));
        return new Guid(hash);
    }
}
