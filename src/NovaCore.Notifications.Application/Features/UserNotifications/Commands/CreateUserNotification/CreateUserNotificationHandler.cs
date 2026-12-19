using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.CreateUserNotification;

public sealed class CreateUserNotificationHandler(
    INotificationCenter notificationCenter) : ICommandHandler<CreateUserNotificationCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateUserNotificationCommand request,
        CancellationToken ct = default)
    {
        var content = new UserNotificationContent
        {
            Category = request.Category,
            Type = request.Type,
            Title = request.Title,
            Body = request.Body,
            Priority = request.Priority,
        };

        return await notificationCenter.NotifyAsync(
            request.UserId,
            content,
            ct);
    }
}
