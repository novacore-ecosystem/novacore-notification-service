using MongoDB.Driver;

using NovaCore.BuildingBlock.Mongo;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Delivery journal shared by every tenant, so one worker can scan it
/// </summary>
public sealed class MongoDispatchStore(
    IMongoCollection<NotificationDispatch> collection,
    TimeProvider timeProvider) : IDispatchStore
{
    private const int _maxPageSize = 100;

    private static FilterDefinitionBuilder<NotificationDispatch> Filter => Builders<NotificationDispatch>.Filter;
    private static UpdateDefinitionBuilder<NotificationDispatch> Update => Builders<NotificationDispatch>.Update;

    public async Task<bool> TryAddAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        try
        {
            await collection.InsertOneAsync(dispatch, cancellationToken: ct);

            return true;
        }
        catch (MongoWriteException error) when (error.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task UpdateAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        dispatch.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;

        var filter = Filter.Eq(x => x.Id, dispatch.Id);

        await collection.ReplaceOneAsync(
            filter,
            dispatch,
            cancellationToken: ct);
    }

    public async Task<IReadOnlyList<NotificationDispatch>> ClaimDueAsync(
        int batchSize,
        TimeSpan lease,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var isRetryDue = Filter.And(
            Filter.In(
                x => x.Status,
                [DispatchStatus.Failed, DispatchStatus.Pending]),
            Filter.Lte(x => x.NextAttemptAt, now));
        var isAbandoned = Filter.And(
            Filter.Eq(x => x.Status, DispatchStatus.Processing),
            Filter.Lte(x => x.LockedUntil, now));
        var due = Filter.Or(isRetryDue, isAbandoned);

        var claim = Builders<NotificationDispatch>.Update
            .Set(x => x.Status, DispatchStatus.Processing)
            .Set(x => x.LockedUntil, now + lease)
            .Touch(now);
        var options = new FindOneAndUpdateOptions<NotificationDispatch>
        {
            ReturnDocument = ReturnDocument.After,
        };

        // One atomic claim at a time, so two instances never take the same entry
        List<NotificationDispatch> claimed = [];
        while (claimed.Count < batchSize)
        {
            var dispatch = await collection.FindOneAndUpdateAsync(
                due,
                claim,
                options,
                ct);
            if (dispatch is null) break;

            claimed.Add(dispatch);
        }

        return claimed;
    }

    public async Task<NotificationDispatch?> ClaimAsync(
        Guid id,
        Guid? tenantId,
        TimeSpan lease,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var sendable = ToFilter(
            id,
            tenantId) & Filter.In(
                x => x.Status,
                NotificationDispatch.SendableNow);
        var claim = Update
            .Set(x => x.Status, DispatchStatus.Processing)
            .Set(x => x.LockedUntil, now + lease)
            .Set(x => x.PauseReason, null)
            .Set(x => x.ExpiresAt, null)
            .Touch(now);
        var options = new FindOneAndUpdateOptions<NotificationDispatch>
        {
            ReturnDocument = ReturnDocument.After,
        };

        return await collection.FindOneAndUpdateAsync(
            sendable,
            claim,
            options,
            ct);
    }

    public async Task<NotificationDispatch?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default)
    {
        var filter = ToFilter(id, tenantId);

        return await collection
            .Find(filter)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PaginatedResult<DispatchListItemDto>> SearchAsync(
        DispatchFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var number = Math.Max(page, 1);
        var size = Math.Clamp(
            pageSize,
            1,
            _maxPageSize);

        var criteria = ToFilter(filter);
        var totalCount = await collection.CountDocumentsAsync(
            criteria,
            cancellationToken: ct);
        var dispatches = await collection
            .Find(criteria)
            .SortByDescending(x => x.CreatedAt)
            .Skip((number - 1) * size)
            .Limit(size)
            .ToListAsync(ct);

        var items = dispatches
            .Select(DispatchListItemDto.From)
            .ToList();

        return PaginatedResult<DispatchListItemDto>.Create(
            items,
            number,
            size,
            (int)totalCount);
    }

    public async Task<IReadOnlyList<DispatchSummaryDto>> SummarizeAsync(
        DispatchFilter filter,
        CancellationToken ct = default)
    {
        var criteria = ToFilter(filter);
        var groups = await collection
            .Aggregate()
            .Match(criteria)
            .Group(
                x => new { x.Status, x.Channel },
                x => new { x.Key, Count = x.LongCount() })
            .ToListAsync(ct);

        var items = groups
            .Select(x => new DispatchSummaryDto(
                x.Key.Status,
                x.Key.Channel,
                x.Count))
            .ToList();

        return items;
    }

    public async Task<long> PauseAsync(
        DispatchFilter filter,
        string reason,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var waiting = ToFilter(filter) & Filter.In(
            x => x.Status,
            NotificationDispatch.Pausable);
        var pause = Update
            .Set(x => x.Status, DispatchStatus.Paused)
            .Set(x => x.PauseReason, reason)
            .Set(x => x.NextAttemptAt, null)
            .Touch(now);
        var result = await collection.UpdateManyAsync(
            waiting,
            pause,
            cancellationToken: ct);

        return result.ModifiedCount;
    }

    public async Task<long> ResumeAsync(
        DispatchFilter filter,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var paused = ToFilter(filter) & Filter.Eq(
            x => x.Status,
            DispatchStatus.Paused);
        var resume = Update
            .Set(x => x.Status, DispatchStatus.Pending)
            .Set(x => x.PauseReason, null)
            .Set(x => x.NextAttemptAt, now)
            .Touch(now);
        var result = await collection.UpdateManyAsync(
            paused,
            resume,
            cancellationToken: ct);

        return result.ModifiedCount;
    }

    public async Task<long> CancelAsync(
        DispatchFilter filter,
        TimeSpan retention,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var unsent = ToFilter(filter) & Filter.In(
            x => x.Status,
            NotificationDispatch.Cancellable);

        var sensitive = unsent & Filter.Eq(x => x.IsSensitive, true);
        var dropBody = Update
            .Set(x => x.Body, string.Empty)
            .Touch(now);
        await collection.UpdateManyAsync(
            sensitive,
            dropBody,
            cancellationToken: ct);

        var cancel = Update
            .Set(x => x.Status, DispatchStatus.Cancelled)
            .Set(x => x.NextAttemptAt, null)
            .Set(x => x.ExpiresAt, now + retention)
            .Touch(now);
        var result = await collection.UpdateManyAsync(
            unsent,
            cancel,
            cancellationToken: ct);

        return result.ModifiedCount;
    }

    public async Task<long> CountRecentAsync(
        Guid? tenantId,
        string recipient,
        ChannelType channel,
        DateTime since,
        CancellationToken ct = default)
    {
        var filter = Filter.And(
            Filter.Eq(x => x.TenantId, tenantId),
            Filter.Eq(x => x.Recipient, recipient),
            Filter.Eq(x => x.Channel, channel),
            Filter.Gte(x => x.CreatedAt, since),
            Filter.Ne(x => x.Status, DispatchStatus.Rejected));

        return await collection.CountDocumentsAsync(
            filter,
            cancellationToken: ct);
    }

    /// <summary>
    /// Builds the filter of one entry
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <param name="tenantId">Tenant to stay within, or null for any</param>
    /// <returns>The filter</returns>
    private static FilterDefinition<NotificationDispatch> ToFilter(
        Guid id,
        Guid? tenantId)
        => tenantId is null
            ? Filter.Eq(x => x.Id, id)
            : Filter.Eq(x => x.Id, id) & Filter.Eq(x => x.TenantId, tenantId);
    /// <summary>
    /// Builds the filter of a set of criteria
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <returns>The filter</returns>
    private static FilterDefinition<NotificationDispatch> ToFilter(
        DispatchFilter criteria)
    {
        var filter = Filter.Empty;
        if (criteria.Ids is not null)
            filter &= Filter.In(x => x.Id, criteria.Ids);
        if (criteria.TenantId is not null)
            filter &= Filter.Eq(x => x.TenantId, criteria.TenantId);
        if (criteria.AppId is not null)
            filter &= Filter.Eq(x => x.AppId, criteria.AppId);
        if (criteria.Channel is not null)
            filter &= Filter.Eq(x => x.Channel, criteria.Channel.Value);
        if (criteria.Status is not null)
            filter &= Filter.Eq(x => x.Status, criteria.Status.Value);
        if (!string.IsNullOrWhiteSpace(criteria.Recipient))
            filter &= Filter.Eq(x => x.Recipient, criteria.Recipient.Trim());
        if (!string.IsNullOrWhiteSpace(criteria.ReferenceType))
            filter &= Filter.Eq(
                x => x.ReferenceType,
                criteria.ReferenceType.Trim());
        if (!string.IsNullOrWhiteSpace(criteria.ReferenceId))
            filter &= Filter.Eq(
                x => x.ReferenceId,
                criteria.ReferenceId.Trim());
        if (criteria.CreatedFrom is not null)
            filter &= Filter.Gte(x => x.CreatedAt, criteria.CreatedFrom.Value);
        if (criteria.CreatedTo is not null)
            filter &= Filter.Lte(x => x.CreatedAt, criteria.CreatedTo.Value);

        return filter;
    }
}
