namespace SkeletonApp.Domain.UserContext.Constants;

public static class UserConst
{
    public static class Email
    {
        public const int MinLength = 6;
        public const int MaxLength = 160;
        public const string Pattern = @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$";
    }

    public static class Name
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;
    }

    public static class Password
    {
        public const int MinLength = 8;
        public const int MaxLength = 128;
        public const string UppercasePattern = "[A-Z]";
        public const string LowercasePattern = "[a-z]";
        public const string DigitPattern = "[0-9]";
        public const string SpecialCharPattern = "[^a-zA-Z0-9]";
    }

    public static class LockReason
    {
        public const int MaxLength = 500;
    }

    public static class RoleName
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;
    }

    public static class ClientName
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;
    }

    /// <summary>
    /// Paginação da listagem administrativa de usuários. Fonte única compartilhada entre o
    /// handler de ListUsers (que aplica o limite) e o endpoint (que aplica o default).
    /// </summary>
    public static class Paging
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;
        public const int FirstPage = 1;
    }
}
