using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Features.Campaigns.DTOs;
using NovaCore.Notifications.Domain.Campaigns;

namespace NovaCore.Notifications.Application.Features.Campaigns.Queries.GetCampaign;

public sealed class GetCampaignHandler(
    INotificationCampaignReadService campaignReadService) : IQueryHandler<GetCampaignQuery, CampaignDto>
{
    public async Task<CampaignDto> Handle(
        GetCampaignQuery request,
        CancellationToken ct = default)
    {
        var campaign = await campaignReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationCampaign), request.Id);

        return CampaignDto.From(campaign);
    }
}
