using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;
using NovaCore.Notifications.Application.Features.MailSettings.DTOs;

namespace NovaCore.Notifications.Application.Features.MailSettings.Queries.GetMailSettings;

public sealed class GetMailSettingsHandler(
    IMailSettingsReadService readService) : IQueryHandler<GetMailSettingsQuery, MailSettingsDto>
{
    public async Task<MailSettingsDto> Handle(
        GetMailSettingsQuery request,
        CancellationToken ct = default)
    {
        var settings = await readService.FindAsync(ct);
        if (settings is null)
            return new MailSettingsDto(
                false,
                string.Empty,
                string.Empty,
                false,
                false);

        return new MailSettingsDto(
            settings.IsEnabled,
            settings.SenderEmail,
            settings.SenderName,
            settings.EncryptedApiKey.Length > 0,
            true);
    }
}
