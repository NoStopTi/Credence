namespace SkeletonApp.Domain.SharedContext.Permissions;

/// <summary>
/// Permissions of the system built on top of this base. Empty in the base itself:
/// each new project declares its own codes here and never edits the login permissions.
/// </summary>
public static class SystemPermissionsConst
{
    // public static class Orders
    // {
    //     public const string View = "orders.view";
    // }

    public static IReadOnlyList<(string Code, string Description)> All { get; } =
    [
        // (Orders.View, "Visualizar pedidos"),
    ];
}
