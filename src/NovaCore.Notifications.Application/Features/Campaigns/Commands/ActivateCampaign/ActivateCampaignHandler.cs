using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.ActivateCampaign;

public sealed class ActivateCampaignHandler(
    INotificationCampaignWriteService campaignWriteService) : ICommandHandler<ActivateCampaignCommand>
{
    public async Task Handle(
        ActivateCampaignCommand request,
        CancellationToken ct = default)
    {
        await campaignWriteService.ActivateAsync(request.Id, ct);
    }
}
