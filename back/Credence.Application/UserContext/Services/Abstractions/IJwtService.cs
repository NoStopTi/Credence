using Credence.Domain.UserContext.Entities;

namespace Credence.Application.UserContext.Services.Abstractions;

public sealed record JwtToken(string AccessToken, string RefreshToken, DateTime ExpiresAt, DateTime RefreshTokenExpiresAt);

public sealed record ClientToken(string AccessToken, DateTime ExpiresAt);

public interface IJwtService
{
    JwtToken Generate(User user);
    ClientToken GenerateForClient(Client client);
}
