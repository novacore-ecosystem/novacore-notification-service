using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Channels;

public interface INotificationChannelReadService
{
    /// <summary>
    /// Finds the settings of a channel.
    /// </summary>
    /// <param name="channelType">Channel</param>
    /// <returns>The channel, or null when never configured</returns>
    Task<NotificationChannel?> FindAsync(
        ChannelType channelType,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the configured channels.
    /// </summary>
    /// <returns>A collection of channels</returns>
    Task<IReadOnlyList<NotificationChannel>> ListAsync(CancellationToken ct = default);
}
