using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.Application.Features.UserNotifications.DTOs;

public sealed record UserNotificationDto(
    Guid Id,
    string Category,
    string Type,
    string Title,
    string Body,
    string? Metadata,
    NotificationPriority Priority,
    NotificationStatus Status,
    DateTime CreatedAt,
    DateTime? ReadAt)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="notification">Entry</param>
    /// <returns>The DTO</returns>
    public static UserNotificationDto From(UserNotification notification)
        => new(
            notification.Id,
            notification.Category,
            notification.Type,
            notification.Title,
            notification.Body,
            notification.Metadata,
            notification.Priority,
            notification.Status,
            notification.CreatedAt,
            notification.ReadAt);
}
