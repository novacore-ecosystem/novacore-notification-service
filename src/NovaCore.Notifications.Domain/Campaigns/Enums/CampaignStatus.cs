namespace NovaCore.Notifications.Domain.Campaigns.Enums;

/// <summary>
/// Lifecycle of a campaign.
/// </summary>
public enum CampaignStatus
{
    /// <summary>Being prepared.</summary>
    Draft = 1,
    /// <summary>Runs on schedule.</summary>
    Active = 2,
    /// <summary>Stopped for now.</summary>
    Paused = 3,
    /// <summary>Nothing left to run.</summary>
    Completed = 4,
    /// <summary>Retired.</summary>
    Disabled = 5,
}
