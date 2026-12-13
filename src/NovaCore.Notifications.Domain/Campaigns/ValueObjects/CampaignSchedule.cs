using NovaCore.Notifications.Domain.Campaigns.Enums;

namespace NovaCore.Notifications.Domain.Campaigns.ValueObjects;

/// <summary>
/// When a campaign runs.
/// </summary>
public sealed record CampaignSchedule
{
    /// <summary>One run or repeating.</summary>
    public CampaignExecutionType ExecutionType { get; init; }
    /// <summary>First moment it may run, in UTC.</summary>
    public DateTime StartAt { get; init; }
    /// <summary>Last moment it may run, in UTC.</summary>
    public DateTime? EndAt { get; init; }
    /// <summary>Cron expression of a repeating schedule.</summary>
    public string? CronExpression { get; init; }

    /// <summary>
    /// Builds a schedule that is consistent with its execution type.
    /// </summary>
    /// <param name="executionType">Execution type</param>
    /// <param name="startAt">Start moment</param>
    /// <param name="endAt">End moment</param>
    /// <param name="cronExpression">Cron expression</param>
    /// <returns>The schedule</returns>
    public static CampaignSchedule Create(
        CampaignExecutionType executionType,
        DateTime startAt,
        DateTime? endAt = null,
        string? cronExpression = null)
    {
        if (endAt <= startAt)
            throw ExceptionFactory.InvalidRange("The end must be after the start.");

        var hasCron = !string.IsNullOrWhiteSpace(cronExpression);
        if (executionType == CampaignExecutionType.Recurring && !hasCron)
            throw ExceptionFactory.RequiredField("A repeating schedule needs a cron expression.");

        if (executionType == CampaignExecutionType.Once && hasCron)
            throw ExceptionFactory.InvalidFormat("A one-time schedule cannot have a cron expression.");

        return new CampaignSchedule
        {
            ExecutionType = executionType,
            StartAt = startAt,
            EndAt = endAt,
            CronExpression = hasCron
                ? cronExpression!.Trim()
                : null,
        };
    }
}
