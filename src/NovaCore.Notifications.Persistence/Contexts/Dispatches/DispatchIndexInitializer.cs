using Microsoft.Extensions.Hosting;

using MongoDB.Bson;
using MongoDB.Driver;

using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Creates the journal indexes at startup, including the one that deletes expired entries
/// </summary>
public sealed class DispatchIndexInitializer(
    IMongoCollection<NotificationDispatch> collection) : IHostedService
{
    /// <summary>
    /// Creates the indexes
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var keys = Builders<NotificationDispatch>.IndexKeys;
        var hasDedupKey = Builders<NotificationDispatch>.Filter.Type(
            x => x.DedupKey,
            BsonType.String);

        CreateIndexModel<NotificationDispatch>[] indexes =
        [
            new(
                keys.Ascending(x => x.ExpiresAt),
                new CreateIndexOptions
                {
                    ExpireAfter = TimeSpan.Zero,
                }),
            new(
                keys.Ascending(x => x.DedupKey),
                new CreateIndexOptions<NotificationDispatch>
                {
                    Unique = true,
                    PartialFilterExpression = hasDedupKey,
                }),
            new(keys.Ascending(x => x.Status).Ascending(x => x.NextAttemptAt)),
            new(keys.Ascending(x => x.Status).Ascending(x => x.LockedUntil)),
            new(
                keys
                    .Ascending(x => x.TenantId)
                    .Ascending(x => x.Recipient)
                    .Ascending(x => x.Channel)
                    .Ascending(x => x.CreatedAt)),
            new(keys.Ascending(x => x.TenantId).Descending(x => x.CreatedAt)),
            new(keys.Ascending(x => x.AppId).Descending(x => x.CreatedAt)),
            new(keys.Descending(x => x.CreatedAt)),
        ];

        await collection.Indexes.CreateManyAsync(indexes, cancellationToken);
    }

    /// <summary>
    /// Has nothing to release
    /// </summary>
    public Task StopAsync(
        CancellationToken cancellationToken) => Task.CompletedTask;
}
