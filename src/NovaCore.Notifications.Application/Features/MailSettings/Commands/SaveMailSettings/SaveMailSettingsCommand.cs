namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SaveMailSettings;

public sealed record SaveMailSettingsCommand(
    bool IsEnabled,
    string SenderEmail,
    string SenderName,
    string? ApiKey) : ICommand;
