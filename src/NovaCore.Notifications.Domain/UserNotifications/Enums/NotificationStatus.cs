namespace NovaCore.Notifications.Domain.UserNotifications.Enums;

/// <summary>
/// Reading state of a notification center entry.
/// </summary>
public enum NotificationStatus
{
    /// <summary>Not seen yet.</summary>
    Unread = 1,
    /// <summary>Seen.</summary>
    Read = 2,
    /// <summary>Hidden from the list.</summary>
    Archived = 3,
}
