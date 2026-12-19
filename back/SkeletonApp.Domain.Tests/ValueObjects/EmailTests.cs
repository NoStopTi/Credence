using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("USER@Example.com", "user@example.com")]
    [InlineData("a.b+tag@sub.example.com", "a.b+tag@sub.example.com")]
    public void Create_NormalizesToLowercase(string input, string expected)
    {
        var email = Email.Create(input);

        Assert.Equal(expected, email.Address);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_NullOrWhitespace_Throws(string? input)
    {
        Assert.Throws<InvalidEmailException>(() => Email.Create(input!));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing-domain@")]
    [InlineData("@missing-local.com")]
    public void Create_InvalidFormat_Throws(string input)
    {
        Assert.Throws<InvalidEmailException>(() => Email.Create(input));
    }

    [Fact]
    public void ImplicitConversion_ToString_ReturnsAddress()
    {
        var email = Email.Create("user@example.com");

        string address = email;

        Assert.Equal("user@example.com", address);
    }
}
