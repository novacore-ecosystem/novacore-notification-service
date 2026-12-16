using Cronos;

using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.Application.Features.Campaigns.Common;

internal static class CampaignCron
{
    /// <summary>
    /// Gets the run after a moment
    /// </summary>
    /// <param name="schedule">Schedule</param>
    /// <param name="after">Moment in UTC</param>
    /// <returns>The next run, or null when the schedule does not repeat</returns>
    internal static DateTime? NextAfter(
        CampaignSchedule schedule,
        DateTime after)
        => schedule.CronExpression is null
            ? null
            : CronExpression.Parse(schedule.CronExpression)
                .GetNextOccurrence(after);

    /// <summary>
    /// Whether the text is a cron expression
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>True when valid or empty</returns>
    internal static bool IsValid(string? expression)
        => string.IsNullOrWhiteSpace(expression) || CronExpression.TryParse(
            expression,
            out _);
}
