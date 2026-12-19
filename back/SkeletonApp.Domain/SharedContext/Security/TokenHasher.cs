// Source: ai.library/csharp/security/TokenHasher.cs v1.0
// TokenHasher.cs — one-way hash for high-entropy lookup tokens (refresh, reset, confirmation):
// the database stores the hash, the holder keeps the token, lookup is by equality.
// NOT for passwords or other guessable values (those need BCrypt/Argon2 and a salt).
// Parameters: token (random, at least 128 bits).
// Usage: var stored = TokenHasher.Sha256Hex(token);  // 64 lowercase hex characters
// Version 1.0 — 2026-12-14.

using System.Security.Cryptography;
using System.Text;

namespace SkeletonApp.Domain.SharedContext.Security;

public static class TokenHasher
{
    public const int Sha256HexLength = 64;

    public static string Sha256Hex(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
