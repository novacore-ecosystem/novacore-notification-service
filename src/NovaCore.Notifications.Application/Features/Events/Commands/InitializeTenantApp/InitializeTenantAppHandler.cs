using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Templates;

namespace NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;

public sealed class InitializeTenantAppHandler(
    INotificationTemplateReadService templateReadService,
    INotificationTemplateWriteService templateWriteService,
    INotificationChannelReadService channelReadService,
    INotificationChannelWriteService channelWriteService) : ICommandHandler<InitializeTenantAppCommand>
{
    public async Task Handle(
        InitializeTenantAppCommand request,
        CancellationToken ct = default)
    {
        foreach (var code in SystemTemplates.Required)
        {
            var hasDefault = await templateReadService.ExistsAsync(
                code,
                ChannelType.Email,
                null,
                ct);
            if (!hasDefault)
            {
                var builtIn = BuiltInTranslations(code);
                var tenantDefault = NotificationTemplate.Create(
                    code,
                    code,
                    ChannelType.Email,
                    null,
                    builtIn);
                await templateWriteService.AddAsync(tenantDefault, ct);
            }

            var hasOwn = await templateReadService.ExistsAsync(
                code,
                ChannelType.Email,
                request.AppId,
                ct);
            if (hasOwn) continue;

            // The app starts from what the tenant currently sends, so its edits are not lost
            var source = await templateReadService.FindForRenderAsync(
                code,
                ChannelType.Email,
                null,
                ct);
            var texts = source is null
                ? BuiltInTranslations(code)
                : source.Translations
                    .Select(x => NotificationTemplateTranslation.Create(
                        x.LanguageCode,
                        x.Subject,
                        x.Body))
                    .ToList();
            var appTemplate = NotificationTemplate.Create(
                code,
                $"{request.AppCode}: {code}",
                ChannelType.Email,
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

    /// <summary>
    /// Turns the built-in texts of a code into translations.
    /// </summary>
    /// <param name="code">Template code</param>
    /// <returns>A collection of translations</returns>
    private static List<NotificationTemplateTranslation> BuiltInTranslations(string code)
        => SystemTemplates
            .TextsOf(code)
            .Select(x => NotificationTemplateTranslation.Create(
                x.Key,
                x.Value.Subject,
                x.Value.Body))
            .ToList();
}
