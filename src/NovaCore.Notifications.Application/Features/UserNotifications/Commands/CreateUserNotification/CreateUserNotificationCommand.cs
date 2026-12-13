using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.CreateUserNotification;

public sealed record CreateUserNotificationCommand(
    Guid UserId,
    string Category,
    string Type,
    string Title,
    string Body,
    NotificationPriority Priority) : ICommand<Guid>;
