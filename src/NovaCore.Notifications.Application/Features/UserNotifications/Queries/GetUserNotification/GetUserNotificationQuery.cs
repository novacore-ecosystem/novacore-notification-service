using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Queries.GetUserNotification;

public sealed record GetUserNotificationQuery(
    Guid Id) : IQuery<UserNotificationDto>;
