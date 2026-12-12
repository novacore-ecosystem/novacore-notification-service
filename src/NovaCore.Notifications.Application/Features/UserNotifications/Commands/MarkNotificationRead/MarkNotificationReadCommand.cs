namespace NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkNotificationRead;

public sealed record MarkNotificationReadCommand(Guid Id) : ICommand;
