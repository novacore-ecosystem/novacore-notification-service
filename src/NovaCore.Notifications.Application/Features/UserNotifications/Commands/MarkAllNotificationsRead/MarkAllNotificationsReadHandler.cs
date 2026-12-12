using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.Common;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkAllNotificationsRead;

public sealed class MarkAllNotificationsReadHandler(
    ICurrentUserService currentUser,
    IUserNotificationWriteService notificationWriteService) : ICommandHandler<MarkAllNotificationsReadCommand>
{
    public async Task Handle(
        MarkAllNotificationsReadCommand request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();

        await notificationWriteService.MarkAllReadAsync(userId, ct);
    }
}
