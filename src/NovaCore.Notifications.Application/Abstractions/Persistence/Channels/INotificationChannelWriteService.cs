using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Channels;

public interface INotificationChannelWriteService
{
    /// <summary>
    /// Saves a new channel.
    /// </summary>
    /// <param name="channel">Channel</param>
    Task AddAsync(
        NotificationChannel channel,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the name and settings.
    /// </summary>
    /// <param name="id">Channel id</param>
    /// <param name="displayName">Display name</param>
    /// <param name="settings">Settings</param>
    Task UpdateSettingsAsync(
        Guid id,
        string displayName,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default);

    /// <summary>
    /// Allows sending through a channel.
    /// </summary>
    /// <param name="id">Channel id</param>
    Task EnableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stops sending through a channel.
    /// </summary>
    /// <param name="id">Channel id</param>
    Task DisableAsync(
        Guid id,
        CancellationToken ct = default);
}
