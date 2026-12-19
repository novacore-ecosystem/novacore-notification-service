using MongoDB.Bson.Serialization;

using NovaCore.BuildingBlock.Mongo;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Teaches the driver what the shared document rules do not cover, keeping the domain free of driver attributes
/// </summary>
public static class DispatchMapping
{
    /// <summary>
    /// Registers the mapping once per process
    /// </summary>
    public static void Register()
    {
        MongoDocumentConventions.Register();

        BsonClassMap.TryRegisterClassMap<NotificationDispatch>(map =>
        {
            map.AutoMap();

            // The unique index counts an explicit null as a key
            map
                .MapMember(x => x.DedupKey)
                .SetIgnoreIfNull(true);
        });
    }
}
