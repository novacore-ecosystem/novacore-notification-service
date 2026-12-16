using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.Common;
using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkNotificationRead;

public sealed class MarkNotificationReadHandler(
    ICurrentUserService currentUser,
    IUserNotificationReadService notificationReadService,
    IUserNotificationWriteService notificationWriteService) : ICommandHandler<MarkNotificationReadCommand>
{
    public async Task Handle(
        MarkNotificationReadCommand request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();
        var notification = await notificationReadService.FindAsync(
            request.Id,
            ct);
        if (notification?.UserId != userId)
            throw new NotFoundException(nameof(UserNotification), request.Id);

        await notificationWriteService.MarkReadAsync(request.Id, ct);
    }
}
