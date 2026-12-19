namespace SkeletonApp.Infrastructure.UserContext.Services;

public static class EncryptionKeyProviderConst
{
    public const string ConfigurationKey = "Encryption:Key";

    public const string InvalidKeyMessage =
        "Encryption:Key não configurada ou inválida (32 bytes em base64). " +
        "Defina Encryption__Key no arquivo .env ou como variável de ambiente.";
}
