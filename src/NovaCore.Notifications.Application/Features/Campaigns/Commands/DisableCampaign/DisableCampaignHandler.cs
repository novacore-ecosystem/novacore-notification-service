using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.DisableCampaign;

public sealed class DisableCampaignHandler(
    INotificationCampaignWriteService campaignWriteService) : ICommandHandler<DisableCampaignCommand>
{
    public async Task Handle(
        DisableCampaignCommand request,
        CancellationToken ct = default)
    {
        await campaignWriteService.DisableAsync(request.Id, ct);
    }
}
