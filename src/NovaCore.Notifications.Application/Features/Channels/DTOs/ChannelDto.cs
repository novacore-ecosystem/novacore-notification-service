using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.DTOs;

public sealed record ChannelDto(
    ChannelType ChannelType,
    Guid? AppId,
    string DisplayName,
    bool IsEnabled,
    Dictionary<string, string> Settings)
{
    /// <summary>Shown instead of a secret value</summary>
    public const string Mask = "********";

    /// <summary>
    /// Maps a channel with its secrets hidden
    /// </summary>
    /// <param name="channel">Channel</param>
    /// <returns>The DTO</returns>
    public static ChannelDto From(NotificationChannel channel)
        => new(
            channel.ChannelType,
            channel.AppId,
            channel.DisplayName,
            channel.IsEnabled,
            channel.Settings.ToDictionary(
                x => x.Key,
                x => IsSecret(x.Key) ? Mask : x.Value));

    /// <summary>
    /// Whether a setting holds a secret
    /// </summary>
    /// <param name="key">Setting key</param>
    /// <returns>True when secret</returns>
    public static bool IsSecret(string key)
        => key.Contains("token", StringComparison.OrdinalIgnoreCase)
            || key.Contains("secret", StringComparison.OrdinalIgnoreCase)
            || key.Contains("password", StringComparison.OrdinalIgnoreCase);
}
