namespace NovaCore.Notifications.Infrastructure.Realtime;

internal static class HubGroups
{
    /// <summary>
    /// Group of one user.
    /// </summary>
    /// <param name="userId">User</param>
    /// <returns>Group name</returns>
    internal static string User(Guid userId) => $"user:{userId}";

    /// <summary>
    /// Group of a role inside a tenant.
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <param name="role">Role</param>
    /// <returns>Group name</returns>
    internal static string Role(
        Guid? tenantId,
        string role)
        => $"role:{tenantId?.ToString() ?? "host"}:{role}";

    /// <summary>
    /// Group of everyone of a tenant.
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    /// <returns>Group name</returns>
    internal static string Tenant(Guid tenantId) => $"tenant:{tenantId}";
}
