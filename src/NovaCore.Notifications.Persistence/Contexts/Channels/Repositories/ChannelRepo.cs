using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Channels.Repositories;

public sealed class ChannelRepo(NotificationDbContext context)
    : NotificationBaseRepository<NotificationChannel>(context), IChannelRepository
{
}
