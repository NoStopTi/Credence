using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Domain.Tests.Entities;

public class RoleAndClientManagementTests
{
    private const string SampleView = "sample.view";
    private const string OtherView = "other.view";

    private static Permission CreatePermission(string code) =>
        Permission.Create(Guid.NewGuid(), code, code);

    [Fact]
    public void Role_Rename_ChangesName()
    {
        var role = Role.Create("Support");

        role.Rename("Suporte");

        Assert.Equal("Suporte", role.Name.Value);
    }

    [Fact]
    public void Role_Rename_Blank_Throws()
    {
        var role = Role.Create("Support");

        Assert.Throws<InvalidRoleNameException>(() => role.Rename(""));
    }

    [Fact]
    public void Role_SetPermissions_ReplacesTheWholeSet()
    {
        var role = Role.Create("Support");
        role.GrantPermission(CreatePermission(SampleView));
        var sales = CreatePermission(OtherView);

        role.SetPermissions([sales]);

        Assert.Single(role.Permissions);
        Assert.Equal(OtherView, role.Permissions[0].Code);
    }

    [Fact]
    public void Role_SetPermissions_WithEmptyList_ClearsThem()
    {
        var role = Role.Create("Support");
        role.GrantPermission(CreatePermission(SampleView));

        role.SetPermissions([]);

        Assert.Empty(role.Permissions);
    }

    [Fact]
    public void Client_Rename_ChangesName()
    {
        var client = Client.Create("client-id", "secret-hash", "Agente");

        client.Rename("Agente NOTE-042");

        Assert.Equal("Agente NOTE-042", client.Name.Value);
    }

    [Fact]
    public void Client_RotateSecret_ReplacesHashAndKeepsIdentityAndPermissions()
    {
        var client = Client.Create("client-id", "old-hash", "Agente");
        client.GrantPermission(CreatePermission("machines.heartbeat"));

        client.RotateSecret("new-hash");

        Assert.Equal("new-hash", client.SecretHash);
        Assert.Equal("client-id", client.ClientId);
        Assert.Single(client.Permissions);
        Assert.True(client.IsActive);
    }

    [Fact]
    public void Client_SetPermissions_ReplacesTheWholeSet()
    {
        var client = Client.Create("client-id", "secret-hash", "Agente");
        client.GrantPermission(CreatePermission("machines.heartbeat"));

        client.SetPermissions([CreatePermission("machines.report")]);

        Assert.Single(client.Permissions);
        Assert.Equal("machines.report", client.Permissions[0].Code);
    }
}
