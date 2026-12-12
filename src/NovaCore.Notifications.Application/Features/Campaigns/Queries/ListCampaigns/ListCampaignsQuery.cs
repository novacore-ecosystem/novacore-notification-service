using NovaCore.Notifications.Application.Features.Campaigns.DTOs;

namespace NovaCore.Notifications.Application.Features.Campaigns.Queries.ListCampaigns;

public sealed record ListCampaignsQuery(
    int Page,
    int PageSize) : IQuery<PaginatedResult<CampaignDto>>;
