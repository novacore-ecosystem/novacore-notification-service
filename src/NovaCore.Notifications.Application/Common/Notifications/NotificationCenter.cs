using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Common.Notifications;

/// <summary>
/// Keeps the stored entry and the live push together
/// </summary>
public sealed class NotificationCenter(
    IUserNotificationWriteService notificationWriteService,
    IRealtimeNotifier realtimeNotifier,
    IAppLogger<NotificationCenter> logger) : INotificationCenter
{
    /// <summary>Client method that receives a new entry</summary>
    public const string ReceivedEvent = "ReceiveNotification";

    public async Task<Guid> NotifyAsync(
        Guid userId,
        UserNotificationContent content,
        CancellationToken ct = default)
    {
        var notification = UserNotification.Create(userId, content);
        await notificationWriteService.AddAsync(notification, ct);

        // The entry is already saved, so a failed push must not undo or repeat the whole action
        try
        {
            var dto = UserNotificationDto.From(notification);
            await realtimeNotifier.ToUserAsync(
                userId,
                ReceivedEvent,
                dto,
                ct);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.Error(
                error,
                "Live push of notification {NotificationId} failed",
                notification.Id);
        }

        return notification.Id;
    }
}
