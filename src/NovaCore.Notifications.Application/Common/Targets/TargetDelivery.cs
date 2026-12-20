using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Common.Targets;

/// <summary>
/// Turns the targets of rules and campaigns into center entries and dispatches
/// </summary>
public sealed class TargetDelivery(
    INotificationTemplateReadService templateReadService,
    INotificationCenter notificationCenter,
    INotificationDispatcher dispatcher,
    IAppLogger<TargetDelivery> logger) : ITargetDelivery
{
    public async Task DeliverAsync(
        TargetedDelivery delivery,
        CancellationToken ct = default)
    {
        var targets = delivery.Targets
            .Where(x => x.IsEnabled)
            .ToList();

        foreach (var target in targets)
        {
            var template = await templateReadService.FindAsync(
                target.TemplateId,
                ct);
            if (template is not { IsEnabled: true })
            {
                logger.Warning(
                    "Template {TemplateId} is missing or disabled, target skipped",
                    target.TemplateId);
                continue;
            }

            await DeliverTargetAsync(
                delivery,
                target,
                template,
                ct);
        }
    }

    /// <summary>
    /// Renders one template and hands it to its channel
    /// </summary>
    /// <param name="delivery">Delivery</param>
    /// <param name="target">Target</param>
    /// <param name="template">Template</param>
    private async Task DeliverTargetAsync(
        TargetedDelivery delivery,
        NotificationTarget target,
        NotificationTemplate template,
        CancellationToken ct)
    {
        var translation = template.Translate(
            delivery.Language,
            TemplateResolver.FallbackLanguage);
        var source = new TemplateText(translation.Subject, translation.Body);
        var text = TemplateRenderer.Render(
            source,
            target.Channel,
            delivery.Variables);

        if (target.Channel == ChannelType.InApp)
        {
            if (delivery.UserId is null) return;

            var content = new UserNotificationContent
            {
                Category = delivery.ReferenceType,
                Type = template.Code,
                Title = text.Subject,
                Body = text.Body,
                Priority = target.Priority,
                CampaignId = delivery.CampaignId,
            };
            await notificationCenter.NotifyAsync(
                delivery.UserId.Value,
                content,
                ct);
            return;
        }

        var recipient = AddressFor(target.Channel, delivery);
        if (string.IsNullOrWhiteSpace(recipient))
        {
            logger.Warning(
                "No address for {Channel}, target skipped",
                target.Channel);
            return;
        }

        var request = new DispatchRequest
        {
            Channel = target.Channel,
            AppId = template.AppId,
            Recipient = recipient,
            Subject = text.Subject,
            Body = text.Body,
            ReferenceType = delivery.ReferenceType,
            ReferenceId = delivery.ReferenceId,
            DedupKey = $"{delivery.DedupPrefix}:{recipient}:{target.Channel}:{template.Id}",
            IsRateLimited = delivery.IsRateLimited,
        };
        await dispatcher.DispatchAsync(request, ct);
    }

    /// <summary>
    /// Picks the address a channel uses
    /// </summary>
    /// <param name="channel">Channel</param>
    /// <param name="delivery">Delivery</param>
    /// <returns>The address, or null when unknown</returns>
    private static string? AddressFor(
        ChannelType channel,
        TargetedDelivery delivery)
        => channel switch
        {
            ChannelType.Email => delivery.Email,
            ChannelType.Telegram => delivery.Variables.GetValueOrDefault("telegramChatId"),
            ChannelType.Zalo => delivery.Variables.GetValueOrDefault("zaloUserId"),
            _ => delivery.UserId?.ToString(),
        };
}
