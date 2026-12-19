using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.UserContext.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkeletonApp.Infrastructure.UserContext.Data.Mappings;

public sealed class ClientMap : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable(ClientMapConst.TableName);

        builder.HasKey(x => x.Id)
            .HasName(ClientMapConst.Constraints.PrimaryKey);

        builder.Property(x => x.Id)
            .HasColumnName(ClientMapConst.Columns.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ClientId)
            .HasColumnName(ClientMapConst.Columns.ClientId)
            .HasColumnType(ClientMapConst.ColumnTypes.Varchar)
            .HasMaxLength(ClientMapConst.Lengths.ClientId)
            .IsRequired();

        builder.HasIndex(x => x.ClientId)
            .HasDatabaseName(ClientMapConst.Constraints.ClientIdIndex)
            .IsUnique();

        builder.Property(x => x.SecretHash)
            .HasColumnName(ClientMapConst.Columns.SecretHash)
            .HasColumnType(ClientMapConst.ColumnTypes.Varchar)
            .HasMaxLength(ClientMapConst.Lengths.SecretHash)
            .IsRequired();

        // Owned type pelo mesmo motivo de UserName (ver UserMap).
        builder.OwnsOne(x => x.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName(ClientMapConst.Columns.Name)
                .HasColumnType(ClientMapConst.ColumnTypes.Varchar)
                .HasMaxLength(ClientMapConst.Lengths.Name)
                .IsRequired();
        });

        builder.Navigation(x => x.Name).IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName(ClientMapConst.Columns.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName(ClientMapConst.Columns.CreatedAt)
            .IsRequired();

        builder.HasMany(x => x.Permissions)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                ClientMapConst.ClientPermissions.TableName,
                j => j.HasOne<Permission>().WithMany().HasForeignKey(ClientMapConst.ClientPermissions.PermissionIdColumn),
                j => j.HasOne<Client>().WithMany().HasForeignKey(ClientMapConst.ClientPermissions.ClientIdColumn),
                j =>
                {
                    j.HasKey(ClientMapConst.ClientPermissions.ClientIdColumn, ClientMapConst.ClientPermissions.PermissionIdColumn);
                    j.ToTable(ClientMapConst.ClientPermissions.TableName);
                });

        builder.Navigation(x => x.Permissions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
