namespace NovaCore.Notifications.Domain.Enums;

/// <summary>
/// Way a notification reaches its recipient.
/// </summary>
public enum ChannelType
{
    /// <summary>Entry of the notification center.</summary>
    InApp = 1,
    /// <summary>Email message.</summary>
    Email = 2,
    /// <summary>Telegram bot message.</summary>
    Telegram = 3,
    /// <summary>Facebook message.</summary>
    Facebook = 4,
    /// <summary>Zalo message.</summary>
    Zalo = 5,
    /// <summary>Mobile push.</summary>
    Push = 6,
    /// <summary>Live push to open connections.</summary>
    SignalR = 7,
}
