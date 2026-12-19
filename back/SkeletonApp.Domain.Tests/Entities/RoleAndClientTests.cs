using SkeletonApp.Domain.UserContext.Entities;

namespace SkeletonApp.Domain.Tests.Entities;

public class RoleAndClientTests
{
    private const string SampleView = "sample.view";

    [Fact]
    public void Role_GrantPermission_Twice_DoesNotDuplicate()
    {
        var role = Role.Create("Support");
        var permission = Permission.Create(Guid.NewGuid(), SampleView, "Permissão de exemplo");

        role.GrantPermission(permission);
        role.GrantPermission(permission);

        Assert.Single(role.Permissions);
    }

    [Fact]
    public void Role_RevokePermission_RemovesIt()
    {
        var role = Role.Create("Support");
        var permission = Permission.Create(Guid.NewGuid(), SampleView, "Permissão de exemplo");
        role.GrantPermission(permission);

        role.RevokePermission(permission);

        Assert.Empty(role.Permissions);
    }

    [Fact]
    public void Client_Create_StartsActive()
    {
        var client = Client.Create("client-id", "secret-hash", "integration-01");

        Assert.True(client.IsActive);
        Assert.Empty(client.Permissions);
    }

    [Fact]
    public void Client_Revoke_ThenReactivate_TogglesIsActive()
    {
        var client = Client.Create("client-id", "secret-hash", "integration-01");

        client.Revoke();
        Assert.False(client.IsActive);

        client.Reactivate();
        Assert.True(client.IsActive);
    }

    [Fact]
    public void Client_GrantPermission_Twice_DoesNotDuplicate()
    {
        var client = Client.Create("client-id", "secret-hash", "integration-01");
        var permission = Permission.Create(Guid.NewGuid(), "machines.heartbeat", "Heartbeat");

        client.GrantPermission(permission);
        client.GrantPermission(permission);

        Assert.Single(client.Permissions);
    }
}
