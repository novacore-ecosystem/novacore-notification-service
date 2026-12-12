using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.PauseCampaign;

public sealed class PauseCampaignHandler(
    INotificationCampaignWriteService campaignWriteService) : ICommandHandler<PauseCampaignCommand>
{
    public async Task Handle(
        PauseCampaignCommand request,
        CancellationToken ct = default)
    {
        await campaignWriteService.PauseAsync(request.Id, ct);
    }
}
