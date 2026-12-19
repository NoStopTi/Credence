using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Infrastructure.UserContext.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkeletonApp.Infrastructure.UserContext.Data.Mappings;

public sealed class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(UserMapConst.TableName);

        builder.HasKey(x => x.Id)
            .HasName(UserMapConst.Constraints.PrimaryKey);

        builder.Property(x => x.Id)
            .HasColumnName(UserMapConst.Columns.Id)
            .ValueGeneratedNever();

        // UserName é mapeado como owned type, e não com HasConversion, pelo mesmo motivo de Email:
        // o repositório precisa filtrar por nome (u.Name.Value.Contains(...)) e o EF Core só
        // traduz isso para SQL quando o V.O. é um owned type. Mesma coluna, mesmo tipo e mesmo
        // tamanho de antes — a introdução do V.O. não altera o schema.
        builder.OwnsOne(x => x.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName(UserMapConst.Columns.Name)
                .HasColumnType(UserMapConst.ColumnTypes.Varchar)
                .HasMaxLength(UserMapConst.Lengths.Name)
                .IsRequired();
        });

        builder.Navigation(x => x.Name).IsRequired();

        builder.OwnsOne(x => x.Email, email =>
        {
            email.Property(e => e.Address)
                .HasColumnName(UserMapConst.Columns.Email)
                .HasColumnType(UserMapConst.ColumnTypes.Varchar)
                .HasMaxLength(UserMapConst.Lengths.Email)
                .IsRequired();

            email.HasIndex(e => e.Address)
                .HasDatabaseName(UserMapConst.Constraints.EmailIndex)
                .IsUnique();
        });

        builder.Property(x => x.PasswordHash)
            .HasColumnName(UserMapConst.Columns.PasswordHash)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.PasswordHash)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName(UserMapConst.Columns.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.FailedLoginAttempts)
            .HasColumnName(UserMapConst.Columns.FailedLoginAttempts)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.LockedUntil)
            .HasColumnName(UserMapConst.Columns.LockedUntil);

        builder.Property(x => x.IsManuallyLocked)
            .HasColumnName(UserMapConst.Columns.IsManuallyLocked)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.LockReason)
            .HasColumnName(UserMapConst.Columns.LockReason)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.LockReason);

        builder.Property(x => x.TwoFactorEnabled)
            .HasColumnName(UserMapConst.Columns.TwoFactorEnabled)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.TwoFactorSecret)
            .HasConversion(secret => secret!.Value, raw => EncryptedValue.FromStored(raw))
            .HasColumnName(UserMapConst.Columns.TwoFactorSecret)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.TwoFactorSecret);

        builder.Property(x => x.TwoFactorTemporaryToken)
            .HasColumnName(UserMapConst.Columns.TwoFactorTemporaryToken)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.Token);

        builder.Property(x => x.TwoFactorTemporaryTokenExpiresAt)
            .HasColumnName(UserMapConst.Columns.TwoFactorTemporaryTokenExpiresAt);

        builder.Property(x => x.RefreshToken)
            .HasColumnName(UserMapConst.Columns.RefreshToken)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.Token);

        builder.Property(x => x.RefreshTokenExpiresAt)
            .HasColumnName(UserMapConst.Columns.RefreshTokenExpiresAt);

        builder.Property(x => x.IsEmailConfirmed)
            .HasColumnName(UserMapConst.Columns.IsEmailConfirmed)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.EmailConfirmationToken)
            .HasColumnName(UserMapConst.Columns.EmailConfirmationToken)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.Token);

        builder.Property(x => x.EmailConfirmationTokenExpiresAt)
            .HasColumnName(UserMapConst.Columns.EmailConfirmationTokenExpiresAt);

        builder.Property(x => x.PasswordResetToken)
            .HasColumnName(UserMapConst.Columns.PasswordResetToken)
            .HasColumnType(UserMapConst.ColumnTypes.Varchar)
            .HasMaxLength(UserMapConst.Lengths.Token);

        builder.Property(x => x.PasswordResetTokenExpiresAt)
            .HasColumnName(UserMapConst.Columns.PasswordResetTokenExpiresAt);

        builder.Property(x => x.PasswordExpiresAt)
            .HasColumnName(UserMapConst.Columns.PasswordExpiresAt)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName(UserMapConst.Columns.CreatedAt)
            .IsRequired();

        builder.Property(x => x.LastLoginAt)
            .HasColumnName(UserMapConst.Columns.LastLoginAt);

        builder.HasMany(x => x.Roles)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                RoleMapConst.UserRoles.TableName,
                j => j.HasOne<Role>().WithMany().HasForeignKey(RoleMapConst.UserRoles.RoleIdColumn),
                j => j.HasOne<User>().WithMany().HasForeignKey(RoleMapConst.UserRoles.UserIdColumn),
                j =>
                {
                    j.HasKey(RoleMapConst.UserRoles.UserIdColumn, RoleMapConst.UserRoles.RoleIdColumn);
                    j.ToTable(RoleMapConst.UserRoles.TableName);
                });

        builder.Navigation(x => x.Roles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
