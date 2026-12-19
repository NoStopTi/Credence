// Source: ai.library/csharp/security/IEncryptionKeyProvider.cs v1.1
// IEncryptionKeyProvider.cs — where the symmetric key used by EncryptedValue comes from.
// Implement it over an environment variable, a vault or a key service; GetKey returns 32 bytes,
// in a new array each call, so that no caller can change the provider's key.
// Usage: see EncryptedValue.cs.
// Version 1.1 — 2026-12-14 (GetKey returns a copy).

namespace SkeletonApp.Domain.SharedContext.Security;

public interface IEncryptionKeyProvider
{
    byte[] GetKey();
}
