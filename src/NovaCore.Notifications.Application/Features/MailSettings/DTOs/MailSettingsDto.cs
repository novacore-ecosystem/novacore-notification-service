namespace NovaCore.Notifications.Application.Features.MailSettings.DTOs;

public sealed record MailSettingsDto(
    bool IsEnabled,
    string SenderEmail,
    string SenderName,
    bool HasApiKey,
    bool IsSaved);
