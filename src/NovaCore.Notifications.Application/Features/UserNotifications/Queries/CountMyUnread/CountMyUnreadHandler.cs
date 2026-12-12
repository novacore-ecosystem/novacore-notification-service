using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.Common;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Queries.CountMyUnread;

public sealed class CountMyUnreadHandler(
    ICurrentUserService currentUser,
    IUserNotificationReadService notificationReadService) : IQueryHandler<CountMyUnreadQuery, int>
{
    public async Task<int> Handle(
        CountMyUnreadQuery request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();

        return await notificationReadService.CountUnreadAsync(userId, ct);
    }
}
