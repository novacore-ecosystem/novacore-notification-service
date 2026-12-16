using MongoDB.Bson;
using MongoDB.Bson.Serialization;

using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Persistence.Contexts.Dispatches;

namespace NovaCore.Notifications.UnitTests.Persistence;

public sealed class DispatchMappingTests
{
    [Fact]
    public void Entry_SurvivesARoundTrip()
    {
        DispatchMapping.Register();
        var message = new DispatchMessage
        {
            TenantId = Guid.CreateVersion7(),
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "t",
            ReferenceId = "1",
        };
        var dispatch = NotificationDispatch.Create(
            message,
            new DateTime(
                2026,
                1,
                1,
                0,
                0,
                0,
                DateTimeKind.Utc),
            TimeSpan.FromMinutes(1));

        var document = dispatch.ToBsonDocument();
        var restored = BsonSerializer.Deserialize<NotificationDispatch>(document);

        document["status"].AsString.ShouldBe("Processing");
        document.Contains("dedup_key").ShouldBeFalse();
        restored.Id.ShouldBe(dispatch.Id);
        restored.TenantId.ShouldBe(dispatch.TenantId);
        restored.LockedUntil.ShouldBe(dispatch.LockedUntil);
    }
}
