using MongoDB.Driver;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Hold rules, shared by every tenant like the journal they apply to
/// </summary>
public sealed class MongoDispatchHoldStore(
    IMongoCollection<DispatchHold> collection) : IDispatchHoldStore
{
    public async Task<IReadOnlyList<DispatchHold>> ListAsync(
        CancellationToken ct = default)
    {
        return await collection
            .Find(FilterDefinition<DispatchHold>.Empty)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        DispatchHold hold,
        CancellationToken ct = default)
    {
        await collection.InsertOneAsync(hold, cancellationToken: ct);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default)
    {
        var builder = Builders<DispatchHold>.Filter;
        var filter = builder.Eq(x => x.Id, id);
        if (tenantId is not null)
            filter &= builder.Eq(x => x.TenantId, tenantId);

        var result = await collection.DeleteOneAsync(filter, ct);

        return result.DeletedCount > 0;
    }
}
