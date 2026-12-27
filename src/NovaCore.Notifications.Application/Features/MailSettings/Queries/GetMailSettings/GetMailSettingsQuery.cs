using NovaCore.Notifications.Application.Features.MailSettings.DTOs;

namespace NovaCore.Notifications.Application.Features.MailSettings.Queries.GetMailSettings;

public sealed record GetMailSettingsQuery : IQuery<MailSettingsDto>;
