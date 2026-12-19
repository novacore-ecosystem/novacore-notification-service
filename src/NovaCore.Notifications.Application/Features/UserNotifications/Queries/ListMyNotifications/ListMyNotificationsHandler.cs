using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Application.Features.UserNotifications.Common;
using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Queries.ListMyNotifications;

public sealed class ListMyNotificationsHandler(
    ICurrentUserService currentUser,
    IUserNotificationReadService notificationReadService) : IQueryHandler<ListMyNotificationsQuery, CursorPaginatedResult<UserNotificationDto>>
{
    private const int _maxPageSize = 100;

    public async Task<CursorPaginatedResult<UserNotificationDto>> Handle(
        ListMyNotificationsQuery request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequireUserId();
        var pageSize = Math.Clamp(
            request.PageSize,
            1,
            _maxPageSize);

        Guid? beforeId = Guid.TryParse(request.Cursor, out var cursor)
            ? cursor
            : null;
        var notifications = await notificationReadService.ListAsync(
            userId,
            beforeId,
            pageSize + 1,
            ct);

        var items = notifications
            .Take(pageSize)
            .Select(UserNotificationDto.From)
            .ToList();
        var nextCursor = notifications.Count > pageSize
            ? items[^1].Id.ToString()
            : null;

        return CursorPaginatedResult<UserNotificationDto>.Create(
            items,
            nextCursor);
    }
}
