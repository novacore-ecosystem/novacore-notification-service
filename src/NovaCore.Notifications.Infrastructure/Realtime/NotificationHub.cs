using System.Security.Claims;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Realtime;

/// <summary>
/// Live connection of a signed in user; joins the groups pushes are addressed to
/// </summary>
[Authorize]
public sealed class NotificationHub(
    ITenantRunner tenantRunner,
    IOptions<TenancySettings> tenancy) : Hub
{
    /// <summary>Route of the hub</summary>
    public const string Path = "/hubs/notifications";

    /// <summary>
    /// Joins the groups of the user
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        if (userId is null)
        {
            Context.Abort();
            return;
        }

        var tenantId = GetTenantId();
        await JoinAsync(HubGroups.User(userId.Value));
        if (tenantId is not null)
            await JoinAsync(HubGroups.Tenant(tenantId.Value));

        var roles = Context.User!
            .FindAll(ClaimTypes.Role)
            .Select(x => x.Value)
            .ToList();
        foreach (var role in roles)
            await JoinAsync(HubGroups.Role(tenantId, role));

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Marks one of the caller's notifications as seen
    /// </summary>
    /// <param name="notificationId">Entry id</param>
    public async Task MarkNotificationAsRead(Guid notificationId)
    {
        var userId = GetUserId();

        await tenantRunner.RunAsync(
            GetTenantId(),
            async (services, ct) =>
            {
                var reads = services.GetRequiredService<IUserNotificationReadService>();
                var notification = await reads.FindAsync(notificationId, ct);
                if (notification is null || notification.UserId != userId) return;

                var writes = services.GetRequiredService<IUserNotificationWriteService>();
                await writes.MarkReadAsync(notificationId, ct);
            },
            Context.ConnectionAborted);
    }

    /// <summary>
    /// Adds this connection to a group
    /// </summary>
    /// <param name="group">Group name</param>
    private async Task JoinAsync(string group)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            group,
            Context.ConnectionAborted);
    }

    /// <summary>
    /// Reads the user of the token
    /// </summary>
    /// <returns>The id, or null when the token has none</returns>
    private Guid? GetUserId()
        => Guid.TryParse(
            Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            out var id)
            ? id
            : null;

    /// <summary>
    /// Reads the tenant of the token, which only counts while tenants are on
    /// </summary>
    /// <returns>The id, or null for the host</returns>
    private Guid? GetTenantId()
    {
        if (!tenancy.Value.Enabled) return null;

        return Guid.TryParse(
            Context.User?.FindFirst(AppClaimTypes.TenantId)?.Value,
            out var id)
            ? id
            : null;
    }
}
