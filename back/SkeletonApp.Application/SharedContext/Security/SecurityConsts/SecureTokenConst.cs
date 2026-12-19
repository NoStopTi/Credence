namespace SkeletonApp.Application.SharedContext.Security.SecurityConsts;

/// <summary>
/// Parâmetros dos tokens opacos gerados pelo sistema (confirmação de e-mail, reset de senha,
/// client secret, senha temporária). Fonte única — nenhum handler redeclara tamanho de token.
/// </summary>
public static class SecureTokenConst
{
    /// <summary>256 bits de entropia: o suficiente para um token de uso único não ser adivinhável.</summary>
    public const int DefaultByteLength = 32;

    /// <summary>Senha temporária gerada por um administrador — curta o bastante para ser ditada.</summary>
    public const int TemporaryPasswordByteLength = 9;

    public const string Base64PlusChar = "+";
    public const string Base64SlashChar = "/";
    public const string UrlSafePlusReplacement = "-";
    public const string UrlSafeSlashReplacement = "_";
    public const char Base64PaddingChar = '=';

    /// <summary>
    /// Sufixo anexado à senha temporária para garantir os requisitos de complexidade
    /// (maiúscula, minúscula, dígito e caractere especial) exigidos pelo validador de senha.
    /// </summary>
    public const string TemporaryPasswordComplexitySuffix = "Aa1!";
}
