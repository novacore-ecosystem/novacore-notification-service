using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Notifications.Domain.Channels;

public sealed class NotificationChannel : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest display name.</summary>
    public const int MaxDisplayNameLength = 100;

    /// <summary>Channel these settings belong to.</summary>
    public ChannelType ChannelType { get; private set; }
    /// <summary>App it applies to, or null for the default of the tenant.</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Name shown to operators.</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Whether messages may be sent through the channel.</summary>
    public bool IsEnabled { get; private set; }
    /// <summary>Provider settings by key.</summary>
    [AuditIgnore]
    public Dictionary<string, string> Settings { get; private set; } = [];

    private NotificationChannel()
    {
    }

    #region Settings

    // Which channel is configured and with what.

    /// <summary>
    /// Creates an enabled channel.
    /// </summary>
    /// <param name="channelType">Channel</param>
    /// <param name="appId">App, or null for the default</param>
    /// <param name="displayName">Display name</param>
    /// <param name="settings">Provider settings</param>
    /// <returns>The channel</returns>
    public static NotificationChannel Create(
        ChannelType channelType,
        Guid? appId,
        string displayName,
        IReadOnlyDictionary<string, string> settings)
    {
        if (channelType == ChannelType.InApp)
            throw ExceptionFactory.InvalidState("The notification center has no channel settings.");

        var channel = new NotificationChannel
        {
            Id = Guid.CreateVersion7(),
            ChannelType = channelType,
            AppId = appId,
            IsEnabled = true,
        };
        channel.Update(displayName, settings);

        return channel;
    }

    /// <summary>
    /// Replaces the name and settings.
    /// </summary>
    /// <param name="displayName">Display name</param>
    /// <param name="settings">Provider settings</param>
    public void Update(
        string displayName,
        IReadOnlyDictionary<string, string> settings)
    {
        DisplayName = Guard.Required(
            displayName,
            MaxDisplayNameLength,
            "Display name");
        Settings = new Dictionary<string, string>(settings);
    }

    #endregion

    #region Availability

    // Switching the channel on and off.

    /// <summary>
    /// Allows sending.
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
    }

    /// <summary>
    /// Stops sending.
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
    }

    #endregion
}
