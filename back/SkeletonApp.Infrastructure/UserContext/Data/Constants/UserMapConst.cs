using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Infrastructure.UserContext.Data.Constants;

public static class UserMapConst
{
    public const string TableName = "IAM_users";//IAM = Identity and Access Management

    public static class Constraints
    {
        public const string PrimaryKey = "PK_users";
        public const string EmailIndex = "IX_users_email";
    }

    public static class ColumnTypes
    {
        public const string Varchar = "VARCHAR";
    }

    public static class Columns
    {
        public const string Id = "id";
        public const string Name = "name";
        public const string Email = "email";
        public const string PasswordHash = "password_hash";
        public const string Status = "status";
        public const string FailedLoginAttempts = "failed_login_attempts";
        public const string LockedUntil = "locked_until";
        public const string IsManuallyLocked = "is_manually_locked";
        public const string LockReason = "lock_reason";
        public const string TwoFactorEnabled = "two_factor_enabled";
        public const string TwoFactorSecret = "two_factor_secret";
        public const string TwoFactorTemporaryToken = "two_factor_temporary_token";
        public const string TwoFactorTemporaryTokenExpiresAt = "two_factor_temporary_token_expires_at";
        public const string RefreshToken = "refresh_token";
        public const string RefreshTokenExpiresAt = "refresh_token_expires_at";
        public const string IsEmailConfirmed = "is_email_confirmed";
        public const string EmailConfirmationToken = "email_confirmation_token";
        public const string EmailConfirmationTokenExpiresAt = "email_confirmation_token_expires_at";
        public const string PasswordResetToken = "password_reset_token";
        public const string PasswordResetTokenExpiresAt = "password_reset_token_expires_at";
        public const string PasswordExpiresAt = "password_expires_at";
        public const string CreatedAt = "created_at";
        public const string LastLoginAt = "last_login_at";
    }

    public static class Lengths
    {
        /// <summary>O Domain é o dono do limite (regra 2): a coluna apenas o espelha.</summary>
        public const int Name = UserConst.Name.MaxLength;
        public const int Email = UserConst.Email.MaxLength;
        public const int PasswordHash = 256;
        public const int LockReason = UserConst.LockReason.MaxLength;
        public const int TwoFactorSecret = 256;
        public const int Token = TokenHasher.Sha256HexLength;
    }
}
