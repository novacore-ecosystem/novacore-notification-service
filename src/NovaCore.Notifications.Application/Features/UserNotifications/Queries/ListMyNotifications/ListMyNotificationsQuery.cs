using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Queries.ListMyNotifications;

public sealed record ListMyNotificationsQuery(
    string? Cursor,
    int PageSize) : IQuery<CursorPaginatedResult<UserNotificationDto>>;
