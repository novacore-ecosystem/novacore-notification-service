namespace NovaCore.Notifications.Application.Abstractions.Realtime;

public interface IRealtimeNotifier
{
    /// <summary>
    /// Pushes to the open connections of a user.
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="eventName">Client method</param>
    /// <param name="payload">Payload</param>
    Task ToUserAsync(
        Guid userId,
        string eventName,
        object payload,
        CancellationToken ct = default);

    /// <summary>
    /// Pushes to everyone of the current tenant holding a role.
    /// </summary>
    /// <param name="role">Role</param>
    /// <param name="eventName">Client method</param>
    /// <param name="payload">Payload</param>
    Task ToRoleAsync(
        string role,
        string eventName,
        object payload,
        CancellationToken ct = default);

    /// <summary>
    /// Pushes to everyone of a tenant.
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    /// <param name="eventName">Client method</param>
    /// <param name="payload">Payload</param>
    Task ToTenantAsync(
        Guid tenantId,
        string eventName,
        object payload,
        CancellationToken ct = default);
}
