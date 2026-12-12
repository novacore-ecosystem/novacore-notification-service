namespace NovaCore.Notifications.Domain.Enums;

/// <summary>
/// How often a campaign runs.
/// </summary>
public enum CampaignExecutionType
{
    /// <summary>A single run.</summary>
    Once = 1,
    /// <summary>Repeats on a cron schedule.</summary>
    Recurring = 2,
}
