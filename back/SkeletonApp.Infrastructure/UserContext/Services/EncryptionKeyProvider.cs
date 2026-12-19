using SkeletonApp.Domain.SharedContext.Security;
using Microsoft.Extensions.Configuration;

namespace SkeletonApp.Infrastructure.UserContext.Services;

/// <summary>Reads the AES-256 key (base64) from configuration, failing early when it is unusable.</summary>
public sealed class EncryptionKeyProvider : IEncryptionKeyProvider
{
    private readonly byte[] _key;

    public EncryptionKeyProvider(IConfiguration configuration)
    {
        var encoded = configuration[EncryptionKeyProviderConst.ConfigurationKey];
        var buffer = new byte[EncryptedValue.KeyLength * 2];

        if (string.IsNullOrWhiteSpace(encoded)
            || !Convert.TryFromBase64String(encoded, buffer, out var length)
            || length != EncryptedValue.KeyLength)
            throw new InvalidOperationException(EncryptionKeyProviderConst.InvalidKeyMessage);

        _key = buffer[..length];
    }

    public byte[] GetKey() => [.. _key];
}
