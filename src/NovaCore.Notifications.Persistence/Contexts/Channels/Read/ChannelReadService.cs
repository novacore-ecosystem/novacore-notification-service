using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Channels.Read;

public sealed class ChannelReadService(NotificationDbContext context)
    : INotificationChannelReadService, IPersistenceService
{
    public async Task<NotificationChannel?> FindAsync(
        ChannelType channelType,
        CancellationToken ct = default)
    {
        return await context.Channels
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ChannelType == channelType, ct);
    }

    public async Task<IReadOnlyList<NotificationChannel>> ListAsync(CancellationToken ct = default)
    {
        return await context.Channels
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }
}
