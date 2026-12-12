using NovaCore.Notifications.Domain.Campaigns;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;

public interface INotificationCampaignWriteService
{
    /// <summary>
    /// Saves a new campaign.
    /// </summary>
    /// <param name="campaign">Campaign</param>
    Task AddAsync(
        NotificationCampaign campaign,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the definition.
    /// </summary>
    /// <param name="id">Campaign id</param>
    /// <param name="change">New definition</param>
    Task UpdateDefinitionAsync(
        Guid id,
        NotificationCampaign change,
        CancellationToken ct = default);

    /// <summary>
    /// Starts or resumes a campaign.
    /// </summary>
    /// <param name="id">Campaign id</param>
    Task ActivateAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Pauses a campaign.
    /// </summary>
    /// <param name="id">Campaign id</param>
    Task PauseAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Retires a campaign.
    /// </summary>
    /// <param name="id">Campaign id</param>
    Task DisableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Records a run and the next one.
    /// </summary>
    /// <param name="id">Campaign id</param>
    /// <param name="executedAt">Moment of the run</param>
    /// <param name="nextAt">Next moment</param>
    Task RecordExecutionAsync(
        Guid id,
        DateTime executedAt,
        DateTime? nextAt,
        CancellationToken ct = default);
}
