using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Channels;

public interface INotificationChannelReadService
{
    /// <summary>
    /// Finds the settings saved for exactly one app, or for the tenant default
    /// </summary>
    /// <param name="channelType">Channel</param>
    /// <param name="appId">App, or null for the default</param>
    /// <returns>The channel, or null when never configured</returns>
    Task<NotificationChannel?> FindAsync(
        ChannelType channelType,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the settings to send with: those of the app, else the tenant default
    /// </summary>
    /// <param name="channelType">Channel</param>
    /// <param name="appId">App the message belongs to</param>
    /// <returns>The channel, or null when neither is configured</returns>
    Task<NotificationChannel?> FindForSendingAsync(
        ChannelType channelType,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the configured channels
    /// </summary>
    /// <returns>A collection of channels</returns>
    Task<IReadOnlyList<NotificationChannel>> ListAsync(
        CancellationToken ct = default);
}
