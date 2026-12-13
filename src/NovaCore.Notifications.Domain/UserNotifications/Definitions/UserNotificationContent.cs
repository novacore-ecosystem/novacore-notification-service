using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.Domain.UserNotifications.Definitions;

public sealed record UserNotificationContent
{
    /// <summary>Broad group of the entry.</summary>
    public required string Category { get; init; }
    /// <summary>Specific kind of the entry.</summary>
    public required string Type { get; init; }
    /// <summary>Title.</summary>
    public required string Title { get; init; }
    /// <summary>Body.</summary>
    public required string Body { get; init; }
    /// <summary>Importance.</summary>
    public NotificationPriority Priority { get; init; } = NotificationPriority.Normal;
    /// <summary>Extra data for the client, as JSON.</summary>
    public string? Metadata { get; init; }
    /// <summary>Moment it stops being shown.</summary>
    public DateTime? ExpiresAt { get; init; }
    /// <summary>Campaign that produced it.</summary>
    public Guid? CampaignId { get; init; }
}
