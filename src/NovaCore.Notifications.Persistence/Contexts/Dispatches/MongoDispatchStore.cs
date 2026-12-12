using MongoDB.Driver;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Delivery journal shared by every tenant, so one worker can scan it.
/// </summary>
public sealed class MongoDispatchStore(
    IMongoCollection<NotificationDispatch> collection,
    TimeProvider timeProvider) : IDispatchStore
{
    private const int _maxPageSize = 100;

    private static FilterDefinitionBuilder<NotificationDispatch> Filter => Builders<NotificationDispatch>.Filter;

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
            Filter.Eq(x => x.Status, DispatchStatus.Failed),
            Filter.Lte(x => x.NextAttemptAt, now));
        var isAbandoned = Filter.And(
            Filter.Eq(x => x.Status, DispatchStatus.Processing),
            Filter.Lte(x => x.LockedUntil, now));
        var due = Filter.Or(isRetryDue, isAbandoned);

        var claim = Builders<NotificationDispatch>.Update
            .Set(x => x.Status, DispatchStatus.Processing)
            .Set(x => x.LockedUntil, now + lease);
        var options = new FindOneAndUpdateOptions<NotificationDispatch> { ReturnDocument = ReturnDocument.After };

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

    public async Task<NotificationDispatch?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default)
    {
        var filter = Filter.And(
            Filter.Eq(x => x.Id, id),
            Filter.Eq(x => x.TenantId, tenantId));

        return await collection
            .Find(filter)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PaginatedResult<DispatchListItemDto>> SearchAsync(
        DispatchSearch search,
        CancellationToken ct = default)
    {
        var page = Math.Max(search.Page, 1);
        var pageSize = Math.Clamp(
            search.PageSize,
            1,
            _maxPageSize);
        var filter = ToFilter(search);

        var totalCount = await collection.CountDocumentsAsync(filter, cancellationToken: ct);
        var dispatches = await collection
            .Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        var items = dispatches
            .Select(DispatchListItemDto.From)
            .ToList();

        return PaginatedResult<DispatchListItemDto>.Create(
            items,
            page,
            pageSize,
            (int)totalCount);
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

        return await collection.CountDocumentsAsync(filter, cancellationToken: ct);
    }

    /// <summary>
    /// Builds the filter of a search.
    /// </summary>
    /// <param name="search">Search</param>
    /// <returns>The filter</returns>
    private static FilterDefinition<NotificationDispatch> ToFilter(DispatchSearch search)
    {
        var filter = Filter.Eq(x => x.TenantId, search.TenantId);

        if (search.Status is not null)
            filter &= Filter.Eq(x => x.Status, search.Status.Value);
        if (search.Channel is not null)
            filter &= Filter.Eq(x => x.Channel, search.Channel.Value);
        if (!string.IsNullOrWhiteSpace(search.Recipient))
            filter &= Filter.Eq(x => x.Recipient, search.Recipient.Trim());

        return filter;
    }
}
