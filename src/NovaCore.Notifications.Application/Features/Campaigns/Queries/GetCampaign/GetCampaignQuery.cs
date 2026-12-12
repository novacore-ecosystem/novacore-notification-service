using NovaCore.Notifications.Application.Features.Campaigns.DTOs;

namespace NovaCore.Notifications.Application.Features.Campaigns.Queries.GetCampaign;

public sealed record GetCampaignQuery(Guid Id) : IQuery<CampaignDto>;
