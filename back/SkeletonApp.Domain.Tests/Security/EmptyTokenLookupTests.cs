using SkeletonApp.Infrastructure.UserContext.Repositories;

namespace SkeletonApp.Domain.Tests.Security;

/// <summary>
/// An empty token must find nobody: a search for null would match any user without that token,
/// and a refresh without a token would hand out a session. The repository gets no database here,
/// so these tests fail as soon as a lookup goes past its guard.
/// </summary>
public class EmptyTokenLookupTests
{
    private readonly UserRepository _repository = new(null!);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task RefreshToken_Empty_FindsNobody(string? token) =>
        Assert.Null(await _repository.FindByRefreshTokenAsync(token!, TestContext.Current.CancellationToken));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task EmailConfirmationToken_Empty_FindsNobody(string? token) =>
        Assert.Null(await _repository.FindByEmailConfirmationTokenAsync(token!, TestContext.Current.CancellationToken));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task PasswordResetToken_Empty_FindsNobody(string? token) =>
        Assert.Null(await _repository.FindByPasswordResetTokenAsync(token!, TestContext.Current.CancellationToken));
}
