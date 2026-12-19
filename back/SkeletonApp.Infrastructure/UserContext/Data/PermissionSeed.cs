using System.Security.Cryptography;
using System.Text;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using Microsoft.EntityFrameworkCore;

namespace SkeletonApp.Infrastructure.UserContext.Data;

/// <summary>
/// Semeia os códigos de permissão definidos em <see cref="PermissionsConst"/> com IDs
/// determinísticos (derivados do código), para que HasData gere o mesmo INSERT
/// independentemente da ordem em que os códigos aparecem na lista.
/// </summary>
public static class PermissionSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var seedData = PermissionsConst.All
            .Select(p => new { Id = DeterministicId(p.Code), p.Code, p.Description });

        modelBuilder.Entity<Permission>().HasData(seedData);
    }

    /// <summary>Público para que <see cref="RoleSeed"/> referencie os mesmos IDs de permissão nos vínculos role_permissions.</summary>
    public static Guid DeterministicId(string code)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes($"permission:{code}"));
        return new Guid(hash);
    }
}
