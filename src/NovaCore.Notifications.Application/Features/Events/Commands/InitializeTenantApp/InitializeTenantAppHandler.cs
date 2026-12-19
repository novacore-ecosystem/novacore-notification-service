using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;

namespace NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;

public sealed class InitializeTenantAppHandler(
    ISystemTemplateProvisioner templateProvisioner,
    INotificationTemplateReadService templateReadService,
    INotificationTemplateWriteService templateWriteService,
    INotificationChannelReadService channelReadService,
    INotificationChannelWriteService channelWriteService) : ICommandHandler<InitializeTenantAppCommand>
{
    public async Task Handle(
        InitializeTenantAppCommand request,
        CancellationToken ct = default)
    {
        await templateProvisioner.EnsureDefaultsAsync(ct);

        // Only mail is sent per app
        var mails = SystemTemplates.All
            .Where(x => x.Channel == ChannelType.Email)
            .ToList();
        foreach (var definition in mails)
        {
            var hasOwn = await templateReadService.ExistsAsync(
                definition.Code,
                ChannelType.Email,
                request.AppId,
                ct);
            if (hasOwn) continue;

            // The app starts from what the tenant currently sends, so its edits are not lost
            var source = await templateReadService.FindForRenderAsync(
                definition.Code,
                ChannelType.Email,
                null,
                ct);
            var texts = source is null
                ? definition.Translations()
                : source.Translations
                    .Select(x => NotificationTemplateTranslation.Create(
                        x.LanguageCode,
                        x.Subject,
                        x.Body))
                    .ToList();
            var appTemplate = NotificationTemplate.CreateSystem(
                definition,
                $"{request.AppCode}: {definition.Code}",
                request.AppId,
                texts);
            await templateWriteService.AddAsync(appTemplate, ct);
        }

        var channel = await channelReadService.FindAsync(
            ChannelType.Email,
            null,
            ct);
        if (channel is null)
        {
            // Only the tenant default: an empty channel of the app would hide the sender set here
            var defaultChannel = NotificationChannel.Create(
                ChannelType.Email,
                null,
                "Email",
                new Dictionary<string, string>());
            await channelWriteService.AddAsync(defaultChannel, ct);
        }
    }
}
