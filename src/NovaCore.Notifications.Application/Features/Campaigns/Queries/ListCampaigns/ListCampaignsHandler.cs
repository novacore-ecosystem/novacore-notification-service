using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Features.Campaigns.DTOs;

namespace NovaCore.Notifications.Application.Features.Campaigns.Queries.ListCampaigns;

public sealed class ListCampaignsHandler(
    INotificationCampaignReadService campaignReadService) : IQueryHandler<ListCampaignsQuery, PaginatedResult<CampaignDto>>
{
    public async Task<PaginatedResult<CampaignDto>> Handle(
        ListCampaignsQuery request,
        CancellationToken ct = default)
    {
        var page = await campaignReadService.ListAsync(
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(CampaignDto.From)
            .ToList();

        return PaginatedResult<CampaignDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
