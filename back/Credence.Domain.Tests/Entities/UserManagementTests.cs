using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Entities;
using Credence.Domain.UserContext.Exceptions;
using Credence.Domain.UserContext.ValueObjects;

namespace Credence.Domain.Tests.Entities;

/// <summary>Comportamentos de gerenciamento de usuário: edição, papéis, e-mail e sessão.</summary>
public class UserManagementTests
{
    private static User CreateUser() =>
        User.Create("Jane Doe", Email.Create("jane@example.com"), "hashed-password", DateTime.UtcNow.AddDays(90));

    private static Role CreateRole(string name, params string[] permissionCodes)
    {
        var role = Role.Create(name);

        foreach (var code in permissionCodes)
            role.GrantPermission(Permission.Create(Guid.NewGuid(), code, code));

        return role;
    }

    [Fact]
    public void Rename_ChangesDisplayName()
    {
        var user = CreateUser();

        user.Rename("Jane Smith");

        Assert.Equal("Jane Smith", user.Name.Value);
    }

    [Fact]
    public void Rename_Blank_Throws()
    {
        var user = CreateUser();

        Assert.Throws<InvalidUserNameException>(() => user.Rename(" "));
    }

    [Fact]
    public void ChangeEmail_ToNewAddress_ResetsConfirmationAndSession()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation("token", DateTime.UtcNow.AddHours(1));
        user.ConfirmEmail("token");
        user.SetRefreshToken("refresh", DateTime.UtcNow.AddDays(7));

        user.ChangeEmail(Email.Create("new@example.com"));

        Assert.Equal("new@example.com", user.Email.Address);
        Assert.False(user.IsEmailConfirmed);
        Assert.Null(user.RefreshToken);
    }

    [Fact]
    public void ChangeEmail_ToSameAddress_KeepsConfirmationAndSession()
    {
        var user = CreateUser();
        user.RequestEmailConfirmation("token", DateTime.UtcNow.AddHours(1));
        user.ConfirmEmail("token");
        user.SetRefreshToken("refresh", DateTime.UtcNow.AddDays(7));

        user.ChangeEmail(Email.Create("jane@example.com"));

        Assert.True(user.IsEmailConfirmed);
        Assert.Equal("refresh", user.RefreshToken);
    }

    [Fact]
    public void ConfirmEmailAdministratively_ConfirmsWithoutToken()
    {
        var user = CreateUser();

        user.ConfirmEmailAdministratively();

        Assert.True(user.IsEmailConfirmed);
    }

    [Fact]
    public void ConfirmEmailAdministratively_WhenAlreadyConfirmed_Throws()
    {
        var user = CreateUser();
        user.ConfirmEmailAdministratively();

        Assert.Throws<EmailAlreadyConfirmedException>(user.ConfirmEmailAdministratively);
    }

    [Fact]
    public void Lock_RevokesRefreshToken()
    {
        var user = CreateUser();
        user.SetRefreshToken("refresh", DateTime.UtcNow.AddDays(7));

        user.Lock("Desligamento");

        Assert.Null(user.RefreshToken);
        Assert.True(user.IsLocked(DateTime.UtcNow));
    }

    [Fact]
    public void SetRoles_ReplacesTheWholeSet()
    {
        var user = CreateUser();
        user.AssignRole(CreateRole("Support"));
        var finance = CreateRole("Finance", PermissionsConst.FinancialReports.View);

        user.SetRoles([finance]);

        Assert.Single(user.Roles);
        Assert.Equal("Finance", user.Roles[0].Name.Value);
    }

    [Fact]
    public void SetRoles_WithEmptyList_RemovesAllRoles()
    {
        var user = CreateUser();
        user.AssignRole(CreateRole("Support"));

        user.SetRoles([]);

        Assert.Empty(user.Roles);
    }

    [Fact]
    public void SetRoles_IgnoresDuplicates()
    {
        var user = CreateUser();
        var support = CreateRole("Support");

        user.SetRoles([support, support]);

        Assert.Single(user.Roles);
    }

    [Fact]
    public void EffectivePermissionCodes_UnionsRolesAndDeduplicates()
    {
        var user = CreateUser();
        var first = CreateRole("Support", PermissionsConst.Employees.View, PermissionsConst.Machines.View);
        var second = CreateRole("Finance", PermissionsConst.Employees.View, PermissionsConst.Sales.View);

        user.SetRoles([first, second]);

        Assert.Equal(
            [PermissionsConst.Employees.View, PermissionsConst.Machines.View, PermissionsConst.Sales.View],
            user.EffectivePermissionCodes());
    }

    [Fact]
    public void HasPermission_ReflectsRolePermissions()
    {
        var user = CreateUser();
        user.SetRoles([CreateRole("Admins", PermissionsConst.Identity.Admin)]);

        Assert.True(user.HasPermission(PermissionsConst.Identity.Admin));
        Assert.False(user.HasPermission(PermissionsConst.Sales.Delete));
    }

    [Fact]
    public void ChangePassword_ClearsResetTokenAndSession()
    {
        var user = CreateUser();
        user.RequestPasswordReset("reset-token", DateTime.UtcNow.AddMinutes(30));
        user.SetRefreshToken("refresh", DateTime.UtcNow.AddDays(7));

        user.ChangePassword("new-hash", DateTime.UtcNow.AddDays(90));

        Assert.Null(user.PasswordResetToken);
        Assert.Null(user.RefreshToken);
        Assert.Equal("new-hash", user.PasswordHash);
    }
}
