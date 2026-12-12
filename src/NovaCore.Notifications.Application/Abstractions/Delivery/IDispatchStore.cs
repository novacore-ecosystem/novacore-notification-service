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
    /// Takes entries due for another attempt, so no other instance sends them.
    /// </summary>
    /// <param name="batchSize">Maximum number</param>
    /// <param name="lease">Time to finish them</param>
    /// <returns>A collection of entries</returns>
    Task<IReadOnlyList<NotificationDispatch>> ClaimDueAsync(
        int batchSize,
        TimeSpan lease,
        CancellationToken ct = default);

    /// <summary>
    /// Finds an entry of a tenant.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <returns>The entry, or null when absent</returns>
    Task<NotificationDispatch?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists entries of a tenant, newest first.
    /// </summary>
    /// <param name="search">Filter and page</param>
    /// <returns>A page of entries</returns>
    Task<PaginatedResult<DispatchListItemDto>> SearchAsync(
        DispatchSearch search,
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
