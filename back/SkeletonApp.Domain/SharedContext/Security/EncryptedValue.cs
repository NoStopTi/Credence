// Source: ai.library/csharp/security/EncryptedValue.cs v1.0
// EncryptedValue.cs — value object for a secret that must be read back (TOTP seed, API key):
// AES-256-GCM with a random nonce. Stored form: "v1:" + base64(nonce | tag | ciphertext).
// Not searchable (two encryptions of the same text differ): use TokenHasher for lookup tokens,
// and BCrypt/Argon2 for passwords.
// Parameters: keys (IEncryptionKeyProvider, 32-byte key).
// Usage: var secret = EncryptedValue.Create(raw, keys);  column = secret.Value;
//        var again = EncryptedValue.FromStored(column).Decrypt(keys);
// EF Core: HasConversion(v => v.Value, raw => EncryptedValue.FromStored(raw)).
// Version 1.0 — 2026-12-14.

using System.Security.Cryptography;
using System.Text;

namespace SkeletonApp.Domain.SharedContext.Security;

public sealed class EncryptedValue : IEquatable<EncryptedValue>
{
    public const string Prefix = "v1:";
    public const int KeyLength = 32;

    private const int NonceLength = 12;
    private const int TagLength = 16;

    public string Value { get; }

    private EncryptedValue(string value) => Value = value;

    /// <summary>False for a value written before encryption was introduced.</summary>
    public bool IsEncrypted => Value.StartsWith(Prefix, StringComparison.Ordinal);

    public static EncryptedValue Create(string plainText, IEncryptionKeyProvider keys)
    {
        ArgumentException.ThrowIfNullOrEmpty(plainText);

        var plain = Encoding.UTF8.GetBytes(plainText);
        var payload = new byte[NonceLength + TagLength + plain.Length];
        var nonce = payload.AsSpan(0, NonceLength);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(keys.GetKey(), TagLength);
        aes.Encrypt(nonce, plain, payload.AsSpan(NonceLength + TagLength), payload.AsSpan(NonceLength, TagLength));

        return new EncryptedValue(Prefix + Convert.ToBase64String(payload));
    }

    public static EncryptedValue FromStored(string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);
        return new EncryptedValue(value);
    }

    /// <exception cref="CryptographicException">Wrong key, or the stored value was altered.</exception>
    public string Decrypt(IEncryptionKeyProvider keys)
    {
        if (!IsEncrypted)
            throw new CryptographicException("The stored value is not encrypted.");

        var payload = Convert.FromBase64String(Value[Prefix.Length..]);
        var plain = new byte[payload.Length - NonceLength - TagLength];

        using var aes = new AesGcm(keys.GetKey(), TagLength);
        aes.Decrypt(
            payload.AsSpan(0, NonceLength), payload.AsSpan(NonceLength + TagLength),
            payload.AsSpan(NonceLength, TagLength), plain);

        return Encoding.UTF8.GetString(plain);
    }

    public override string ToString() => "***";
    public bool Equals(EncryptedValue? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as EncryptedValue);
    public override int GetHashCode() => Value.GetHashCode();
}
