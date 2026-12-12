using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Application.Common.Targets;
using NovaCore.Notifications.Application.Features.Campaigns.Common;
using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.RunCampaign;

public sealed class RunCampaignHandler(
    INotificationCampaignReadService campaignReadService,
    INotificationGroupReadService groupReadService,
    IRecipientReadService recipientReadService,
    ITargetDelivery targetDelivery,
    INotificationCampaignWriteService campaignWriteService,
    TimeProvider timeProvider) : ICommandHandler<RunCampaignCommand>
{
    private const int _batchSize = 500;

    public async Task Handle(
        RunCampaignCommand request,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var campaign = await campaignReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationCampaign), request.Id);
        if (!campaign.IsDue(now)) return;

        var group = await groupReadService.FindAsync(campaign.GroupId, ct);
        if (group is { IsEnabled: true })
        {
            Guid? afterId = null;
            IReadOnlyList<Recipient> batch;
            do
            {
                batch = await recipientReadService.ListByGroupAsync(
                    group,
                    afterId,
                    _batchSize,
                    ct);

                foreach (var recipient in batch)
                {
                    var delivery = ToDelivery(campaign, recipient);
                    await targetDelivery.DeliverAsync(delivery, ct);
                }

                afterId = batch.LastOrDefault()?.Id;
            }
            while (batch.Count == _batchSize);
        }

        var nextAt = CampaignCron.NextAfter(campaign.Schedule, now);
        await campaignWriteService.RecordExecutionAsync(
            campaign.Id,
            now,
            nextAt,
            ct);
    }

    /// <summary>
    /// Describes what one recipient gets from this run.
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <param name="recipient">Recipient</param>
    /// <returns>The delivery</returns>
    private static TargetedDelivery ToDelivery(
        NotificationCampaign campaign,
        Recipient recipient)
        => new()
        {
            Targets = campaign.Targets,
            UserId = recipient.Id,
            Email = recipient.Email,
            Language = recipient.Language,
            Variables = new Dictionary<string, string>
            {
                ["displayName"] = recipient.DisplayName,
                ["email"] = recipient.Email,
            },
            ReferenceType = "Campaign",
            ReferenceId = campaign.Id.ToString(),
            DedupPrefix = $"campaign:{campaign.Id}:{campaign.NextExecutionAt:O}",
            CampaignId = campaign.Id,
            IsRateLimited = false,
        };
}
