using NovaCore.BuildingBlock.Domain.Attributes;
using NovaCore.Notifications.Domain.UserNotifications.Definitions;
using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.Domain.UserNotifications;

public sealed class UserNotification : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest category and type.</summary>
    public const int MaxTagLength = 100;
    /// <summary>Longest title.</summary>
    public const int MaxTitleLength = 300;

    /// <summary>User the entry belongs to.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Broad group of the entry.</summary>
    public string Category { get; private set; } = string.Empty;
    /// <summary>Specific kind of the entry.</summary>
    public string Type { get; private set; } = string.Empty;
    /// <summary>Title.</summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>Body.</summary>
    [AuditIgnore]
    public string Body { get; private set; } = string.Empty;
    /// <summary>Extra data for the client, as JSON.</summary>
    [AuditIgnore]
    public string? Metadata { get; private set; }
    /// <summary>Importance.</summary>
    public NotificationPriority Priority { get; private set; }
    /// <summary>Reading state.</summary>
    public NotificationStatus Status { get; private set; }
    /// <summary>Moment it was read.</summary>
    public DateTime? ReadAt { get; private set; }
    /// <summary>Moment it stops being shown.</summary>
    public DateTime? ExpiresAt { get; private set; }
    /// <summary>Campaign that produced it.</summary>
    public Guid? CampaignId { get; private set; }

    private UserNotification()
    {
    }

    #region Content

    // What the entry says and to whom.

    /// <summary>
    /// Creates an unread entry.
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="content">Content</param>
    /// <returns>The entry</returns>
    public static UserNotification Create(
        Guid userId,
        UserNotificationContent content)
    {
        if (userId == Guid.Empty)
            throw ExceptionFactory.RequiredField("A notification needs a user.");

        if (string.IsNullOrWhiteSpace(content.Body))
            throw ExceptionFactory.RequiredField("Body cannot be empty.");

        return new UserNotification
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Category = Guard.Required(
                content.Category,
                MaxTagLength,
                "Category"),
            Type = Guard.Required(
                content.Type,
                MaxTagLength,
                "Type"),
            Title = Guard.Required(
                content.Title,
                MaxTitleLength,
                "Title"),
            Body = content.Body,
            Priority = content.Priority,
            Status = NotificationStatus.Unread,
            Metadata = content.Metadata,
            ExpiresAt = content.ExpiresAt,
            CampaignId = content.CampaignId,
        };
    }

    #endregion

    #region Reading

    // What the user did with the entry.

    /// <summary>
    /// Marks the entry as seen.
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    public void MarkRead(DateTime now)
    {
        if (Status != NotificationStatus.Unread) return;

        Status = NotificationStatus.Read;
        ReadAt = now;
    }

    /// <summary>
    /// Hides the entry.
    /// </summary>
    public void Archive()
    {
        Status = NotificationStatus.Archived;
    }

    #endregion
}
