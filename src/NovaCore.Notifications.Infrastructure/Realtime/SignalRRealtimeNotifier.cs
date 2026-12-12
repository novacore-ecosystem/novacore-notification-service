using Microsoft.AspNetCore.SignalR;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Notifications.Application.Abstractions.Realtime;

namespace NovaCore.Notifications.Infrastructure.Realtime;

/// <summary>
/// Pushes to the groups of the hub.
/// </summary>
/// <remarks>
/// Reaches only connections of this instance until a backplane is added.
/// </remarks>
public sealed class SignalRRealtimeNotifier(
    IHubContext<NotificationHub> hub,
    ICurrentTenant currentTenant) : IRealtimeNotifier
{
    public async Task ToUserAsync(
        Guid userId,
        string eventName,
        object payload,
        CancellationToken ct = default)
    {
        await SendAsync(
            HubGroups.User(userId),
            eventName,
            payload,
            ct);
    }

    public async Task ToRoleAsync(
        string role,
        string eventName,
        object payload,
        CancellationToken ct = default)
    {
        await SendAsync(
            HubGroups.Role(currentTenant.Id, role),
            eventName,
            payload,
            ct);
    }

    public async Task ToTenantAsync(
        Guid tenantId,
        string eventName,
        object payload,
        CancellationToken ct = default)
    {
        await SendAsync(
            HubGroups.Tenant(tenantId),
            eventName,
            payload,
            ct);
    }

    /// <summary>
    /// Calls a client method on one group.
    /// </summary>
    /// <param name="group">Group</param>
    /// <param name="eventName">Client method</param>
    /// <param name="payload">Payload</param>
    private async Task SendAsync(
        string group,
        string eventName,
        object payload,
        CancellationToken ct)
    {
        await hub.Clients
            .Group(group)
            .SendAsync(
                eventName,
                payload,
                ct);
    }
}
