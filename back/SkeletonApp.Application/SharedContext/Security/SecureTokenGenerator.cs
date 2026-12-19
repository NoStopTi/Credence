using System.Security.Cryptography;
using SkeletonApp.Application.SharedContext.Security.SecurityConsts;

namespace SkeletonApp.Application.SharedContext.Security;

/// <summary>
/// Gera os segredos opacos do sistema. Existe para que confirmação de e-mail, reset de senha,
/// client secret e senha temporária compartilhem uma única implementação — antes cada handler
/// tinha a sua cópia privada do mesmo método.
/// </summary>
public static class SecureTokenGenerator
{
    public static string Generate(int byteLength = SecureTokenConst.DefaultByteLength)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Convert.ToBase64String(bytes)
            .Replace(SecureTokenConst.Base64PlusChar, SecureTokenConst.UrlSafePlusReplacement)
            .Replace(SecureTokenConst.Base64SlashChar, SecureTokenConst.UrlSafeSlashReplacement)
            .TrimEnd(SecureTokenConst.Base64PaddingChar);
    }

    /// <summary>
    /// Senha temporária entregue ao usuário por um administrador. O sufixo fixo garante que ela
    /// passe pelas mesmas regras de complexidade cobradas no cadastro — a aleatoriedade real
    /// vem dos bytes sorteados, não do sufixo.
    /// </summary>
    public static string GenerateTemporaryPassword() =>
        Generate(SecureTokenConst.TemporaryPasswordByteLength) + SecureTokenConst.TemporaryPasswordComplexitySuffix;
}
