using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.Common;
using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.ArchiveNotification;

public sealed class ArchiveNotificationHandler(
    ICurrentUserService currentUser,
    IUserNotificationReadService notificationReadService,
    IUserNotificationWriteService notificationWriteService) : ICommandHandler<ArchiveNotificationCommand>
{
    public async Task Handle(
        ArchiveNotificationCommand request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();
        var notification = await notificationReadService.FindAsync(
            request.Id,
            ct);
        if (notification?.UserId != userId)
            throw new NotFoundException(nameof(UserNotification), request.Id);

        await notificationWriteService.ArchiveAsync(request.Id, ct);
    }
}
