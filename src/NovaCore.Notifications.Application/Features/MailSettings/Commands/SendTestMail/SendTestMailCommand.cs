using NovaCore.Notifications.Application.Abstractions.Delivery;

namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SendTestMail;

public sealed record SendTestMailCommand(string To) : ICommand<MailOutcome>;
