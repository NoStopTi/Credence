using Credence.Domain.UserContext.Entities;
using Credence.Infrastructure.UserContext.Data;
using Credence.Infrastructure.UserContext.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Credence.Infrastructure.UserContext.Data.Mappings;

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

        builder.Property(x => x.Name)
            .HasColumnName(RoleMapConst.Columns.Name)
            .HasColumnType(RoleMapConst.ColumnTypes.Varchar)
            .HasMaxLength(RoleMapConst.Lengths.Name)
            .IsRequired();

        builder.HasIndex(x => x.Name)
            .HasDatabaseName(RoleMapConst.Constraints.NameIndex)
            .IsUnique();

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
