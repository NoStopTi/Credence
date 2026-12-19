using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.UserContext.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkeletonApp.Infrastructure.UserContext.Data.Mappings;

public sealed class PermissionMap : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable(PermissionMapConst.TableName);

        builder.HasKey(x => x.Id)
            .HasName(PermissionMapConst.Constraints.PrimaryKey);

        builder.Property(x => x.Id)
            .HasColumnName(PermissionMapConst.Columns.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Code)
            .HasColumnName(PermissionMapConst.Columns.Code)
            .HasColumnType(PermissionMapConst.ColumnTypes.Varchar)
            .HasMaxLength(PermissionMapConst.Lengths.Code)
            .IsRequired();

        builder.HasIndex(x => x.Code)
            .HasDatabaseName(PermissionMapConst.Constraints.CodeIndex)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasColumnName(PermissionMapConst.Columns.Description)
            .HasColumnType(PermissionMapConst.ColumnTypes.Varchar)
            .HasMaxLength(PermissionMapConst.Lengths.Description)
            .IsRequired();
    }
}
