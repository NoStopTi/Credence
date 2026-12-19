using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;

namespace SkeletonApp.Domain.Tests.ValueObjects;

public class NameValueObjectTests
{
    [Fact]
    public void UserName_Create_TrimsSurroundingWhitespace()
    {
        var name = UserName.Create("  Jane Doe  ");

        Assert.Equal("Jane Doe", name.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UserName_Create_Blank_Throws(string value) =>
        Assert.Throws<InvalidUserNameException>(() => UserName.Create(value));

    [Fact]
    public void UserName_Create_TooShort_Throws() =>
        Assert.Throws<InvalidUserNameException>(() => UserName.Create("A"));

    [Fact]
    public void UserName_Create_TooLong_Throws() =>
        Assert.Throws<InvalidUserNameException>(() => UserName.Create(new string('A', 101)));

    [Fact]
    public void UserName_ComparesByValue()
    {
        Assert.Equal(UserName.Create("Jane Doe"), UserName.Create("Jane Doe"));
        Assert.NotEqual(UserName.Create("Jane Doe"), UserName.Create("John Doe"));
    }

    [Fact]
    public void RoleName_Create_Blank_Throws() =>
        Assert.Throws<InvalidRoleNameException>(() => RoleName.Create(" "));

    [Fact]
    public void ClientName_Create_Blank_Throws() =>
        Assert.Throws<InvalidClientNameException>(() => ClientName.Create(" "));
}
