using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

/// <summary>
/// Teaches the driver the shape of a journal entry, keeping the domain free of attributes.
/// </summary>
public static class DispatchMapping
{
    /// <summary>
    /// Registers the mapping once per process.
    /// </summary>
    public static void Register()
    {
        BsonClassMap.TryRegisterClassMap<NotificationDispatch>(map =>
        {
            map.AutoMap();
            map.SetIgnoreExtraElements(true);

            map.MapIdMember(x => x.Id)
                .SetSerializer(new GuidSerializer(GuidRepresentation.Standard));
            map.MapMember(x => x.TenantId)
                .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(GuidRepresentation.Standard)));
            map.MapMember(x => x.AppId)
                .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(GuidRepresentation.Standard)));
            map.MapMember(x => x.Channel)
                .SetSerializer(new EnumSerializer<ChannelType>(BsonType.String));
            map.MapMember(x => x.Status)
                .SetSerializer(new EnumSerializer<DispatchStatus>(BsonType.String));
            map.MapMember(x => x.DedupKey)
                .SetIgnoreIfNull(true);
        });

        BsonClassMap.TryRegisterClassMap<DispatchHold>(map =>
        {
            map.AutoMap();
            map.SetIgnoreExtraElements(true);

            map.MapIdMember(x => x.Id)
                .SetSerializer(new GuidSerializer(GuidRepresentation.Standard));
            map.MapMember(x => x.TenantId)
                .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(GuidRepresentation.Standard)));
            map.MapMember(x => x.AppId)
                .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(GuidRepresentation.Standard)));
            map.MapMember(x => x.Channel)
                .SetSerializer(new NullableSerializer<ChannelType>(new EnumSerializer<ChannelType>(BsonType.String)));
        });
    }
}
