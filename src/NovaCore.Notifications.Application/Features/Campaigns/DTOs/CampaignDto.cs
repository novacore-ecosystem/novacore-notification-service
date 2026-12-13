using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;

namespace NovaCore.Notifications.Application.Features.Campaigns.DTOs;

public sealed record CampaignDto(
    Guid Id,
    string Name,
    string Description,
    Guid GroupId,
    CampaignStatus Status,
    CampaignSchedule Schedule,
    NotificationTarget[] Targets,
    DateTime? LastExecutedAt,
    DateTime? NextExecutionAt)
{
    /// <summary>
    /// Maps a campaign.
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>The DTO</returns>
    public static CampaignDto From(NotificationCampaign campaign)
        => new(
            campaign.Id,
            campaign.Name,
            campaign.Description,
            campaign.GroupId,
            campaign.Status,
            campaign.Schedule,
            [.. campaign.Targets],
            campaign.LastExecutedAt,
            campaign.NextExecutionAt);
}
