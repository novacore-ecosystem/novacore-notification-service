namespace NovaCore.Notifications.Domain.UserNotifications.Enums;

/// <summary>
/// Importance of a notification.
/// </summary>
public enum NotificationPriority
{
    /// <summary>Can wait.</summary>
    Low = 1,
    /// <summary>Default.</summary>
    Normal = 2,
    /// <summary>Shown first.</summary>
    High = 3,
    /// <summary>Needs attention now.</summary>
    Urgent = 4,
}
