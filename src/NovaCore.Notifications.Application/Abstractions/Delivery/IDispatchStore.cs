using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Abstractions.Delivery;

public interface IDispatchStore
{
    /// <summary>
    /// Stores a new entry unless its dedup key exists.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    /// <returns>False when it was already stored</returns>
    Task<bool> TryAddAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);

    /// <summary>
    /// Saves the state of an entry.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task UpdateAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);

    /// <summary>
    /// Takes entries due for an attempt, so no other instance sends them.
    /// </summary>
    /// <param name="batchSize">Maximum number</param>
    /// <param name="lease">Time to finish them</param>
    /// <returns>A collection of entries</returns>
    Task<IReadOnlyList<NotificationDispatch>> ClaimDueAsync(
        int batchSize,
        TimeSpan lease,
        CancellationToken ct = default);

    /// <summary>
    /// Takes one waiting entry to send it at once.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <param name="tenantId">Tenant to stay within, or null for any</param>
    /// <param name="lease">Time to finish it</param>
    /// <returns>The entry, or null when it cannot be taken</returns>
    Task<NotificationDispatch?> ClaimAsync(
        Guid id,
        Guid? tenantId,
        TimeSpan lease,
        CancellationToken ct = default);

    /// <summary>
    /// Finds an entry.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <param name="tenantId">Tenant to stay within, or null for any</param>
    /// <returns>The entry, or null when absent</returns>
    Task<NotificationDispatch?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists entries, newest first.
    /// </summary>
    /// <param name="filter">Criteria</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of entries</returns>
    Task<PaginatedResult<DispatchListItemDto>> SearchAsync(
        DispatchFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Counts entries per status and channel.
    /// </summary>
    /// <param name="filter">Criteria</param>
    /// <returns>A collection of counts</returns>
    Task<IReadOnlyList<DispatchSummaryDto>> SummarizeAsync(
        DispatchFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Pauses the waiting entries that match.
    /// </summary>
    /// <param name="filter">Criteria</param>
    /// <param name="reason">Reason</param>
    /// <returns>Number of entries paused</returns>
    Task<long> PauseAsync(
        DispatchFilter filter,
        string reason,
        CancellationToken ct = default);

    /// <summary>
    /// Puts the paused entries that match back in the queue.
    /// </summary>
    /// <param name="filter">Criteria</param>
    /// <returns>Number of entries resumed</returns>
    Task<long> ResumeAsync(
        DispatchFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Discards the unsent entries that match.
    /// </summary>
    /// <param name="filter">Criteria</param>
    /// <param name="retention">How long they are still kept</param>
    /// <returns>Number of entries discarded</returns>
    Task<long> CancelAsync(
        DispatchFilter filter,
        TimeSpan retention,
        CancellationToken ct = default);

    /// <summary>
    /// Counts entries accepted for a recipient.
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <param name="recipient">Recipient</param>
    /// <param name="channel">Channel</param>
    /// <param name="since">Window start</param>
    /// <returns>The count</returns>
    Task<long> CountRecentAsync(
        Guid? tenantId,
        string recipient,
        ChannelType channel,
        DateTime since,
        CancellationToken ct = default);
}
