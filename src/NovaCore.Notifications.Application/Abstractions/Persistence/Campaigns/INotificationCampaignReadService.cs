using NovaCore.Notifications.Domain.Campaigns;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;

public interface INotificationCampaignReadService
{
    /// <summary>
    /// Finds a campaign.
    /// </summary>
    /// <param name="id">Campaign id</param>
    /// <returns>The campaign, or null when absent</returns>
    Task<NotificationCampaign?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the active campaigns whose next run has come.
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>A collection of ids</returns>
    Task<IReadOnlyList<Guid>> FindDueIdsAsync(
        DateTime now,
        CancellationToken ct = default);

    /// <summary>
    /// Lists campaigns, newest first.
    /// </summary>
    /// <param name="page">Page</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of campaigns</returns>
    Task<PaginatedResult<NotificationCampaign>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default);
}
