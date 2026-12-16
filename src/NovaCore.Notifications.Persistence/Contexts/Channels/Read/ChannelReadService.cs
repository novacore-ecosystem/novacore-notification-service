using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Channels.Read;

public sealed class ChannelReadService(NotificationDbContext context)
    : INotificationChannelReadService, IPersistenceService
{
    public async Task<NotificationChannel?> FindAsync(
        ChannelType channelType,
        Guid? appId,
        CancellationToken ct = default)
    {
        return await context.Channels
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ChannelType == channelType && x.AppId == appId,
                ct);
    }

    public async Task<NotificationChannel?> FindForSendingAsync(
        ChannelType channelType,
        Guid? appId,
        CancellationToken ct = default)
    {
        return await context.Channels
            .AsNoTracking()
            .Where(x => x.ChannelType == channelType)
            .Where(x => x.AppId == null || x.AppId == appId)
            .OrderByDescending(x => x.AppId != null)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<NotificationChannel>> ListAsync(
        CancellationToken ct = default)
    {
        return await context.Channels
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }
}
