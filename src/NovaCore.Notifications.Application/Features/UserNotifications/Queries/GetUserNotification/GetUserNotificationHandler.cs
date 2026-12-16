using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Queries.GetUserNotification;

public sealed class GetUserNotificationHandler(
    IUserNotificationReadService notificationReadService) : IQueryHandler<GetUserNotificationQuery, UserNotificationDto>
{
    public async Task<UserNotificationDto> Handle(
        GetUserNotificationQuery request,
        CancellationToken ct = default)
    {
        var notification = await notificationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(UserNotification), request.Id);

        return UserNotificationDto.From(notification);
    }
}
