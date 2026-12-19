using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.UserContext.Data;
using SkeletonApp.Infrastructure.UserContext.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkeletonApp.Infrastructure.UserContext.Data.Mappings;

public sealed class RoleMap : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable(RoleMapConst.TableName);

        builder.HasKey(x => x.Id)
            .HasName(RoleMapConst.Constraints.PrimaryKey);

        builder.Property(x => x.Id)
            .HasColumnName(RoleMapConst.Columns.Id)
            .ValueGeneratedNever();

        // Owned type pelo mesmo motivo de UserName (ver UserMap): o repositório compara
        // r.Name.Value com a string recebida, e só o owned type é traduzível para SQL.
        builder.OwnsOne(x => x.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName(RoleMapConst.Columns.Name)
                .HasColumnType(RoleMapConst.ColumnTypes.Varchar)
                .HasMaxLength(RoleMapConst.Lengths.Name)
                .IsRequired();

            name.HasIndex(n => n.Value)
                .HasDatabaseName(RoleMapConst.Constraints.NameIndex)
                .IsUnique();

            name.HasData(RoleSeed.AdministratorRoleNameData);
        });

        builder.Navigation(x => x.Name).IsRequired();

        builder.HasData(RoleSeed.AdministratorRole);

        builder.HasMany(x => x.Permissions)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                PermissionMapConst.RolePermissions.TableName,
                j => j.HasOne<Permission>().WithMany().HasForeignKey(PermissionMapConst.RolePermissions.PermissionIdColumn),
                j => j.HasOne<Role>().WithMany().HasForeignKey(PermissionMapConst.RolePermissions.RoleIdColumn),
                j =>
                {
                    j.HasKey(PermissionMapConst.RolePermissions.RoleIdColumn, PermissionMapConst.RolePermissions.PermissionIdColumn);
                    j.ToTable(PermissionMapConst.RolePermissions.TableName);
                    j.HasData(RoleSeed.AdministratorRolePermissions);
                });

        builder.Navigation(x => x.Permissions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
