using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;
using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SaveMailSettings;

public sealed class SaveMailSettingsHandler(
    IMailSettingsReadService readService,
    IMailSettingsWriteService writeService,
    ISecretProtector secretProtector) : ICommandHandler<SaveMailSettingsCommand>
{
    public async Task Handle(
        SaveMailSettingsCommand request,
        CancellationToken ct = default)
    {
        var apiKey = string.IsNullOrWhiteSpace(request.ApiKey)
            ? null
            : secretProtector.Protect(request.ApiKey.Trim());

        var existing = await readService.FindAsync(ct);
        if (existing is null)
        {
            var settings = PlatformMailSettings.Create();
            settings.Update(
                request.IsEnabled,
                request.SenderEmail,
                request.SenderName,
                apiKey);
            await writeService.AddAsync(settings, ct);
            return;
        }

        await writeService.UpdateAsync(
            existing.Id,
            request.IsEnabled,
            request.SenderEmail,
            request.SenderName,
            apiKey,
            ct);
    }
}
