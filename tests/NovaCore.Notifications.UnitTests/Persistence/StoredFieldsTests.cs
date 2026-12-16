using MongoDB.Bson;

using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Persistence.Contexts.Dispatches;

namespace NovaCore.Notifications.UnitTests.Persistence;

/// <summary>
/// Pins the stored field names: a changed name leaves saved data unreadable
/// </summary>
public sealed class StoredFieldsTests
{
    public StoredFieldsTests() => DispatchMapping.Register();

    [Fact]
    public void Journal_Entry()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "t",
            ReferenceId = "1",
            DedupKey = "k",
        };
        var dispatch = NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));

        var stored = dispatch.ToBsonDocument();

        stored.Names.ShouldBe(
            [
                "_id",
                "tenant_id",
                "app_id",
                "channel",
                "recipient",
                "subject",
                "body",
                "reference_type",
                "reference_id",
                "dedup_key",
                "is_sensitive",
                "status",
                "attempts",
                "next_attempt_at",
                "locked_until",
                "last_error",
                "pause_reason",
                "created_at",
                "updated_at",
                "sent_at",
                "expires_at",
            ],
            ignoreOrder: true);
    }

    [Fact]
    public void Hold()
    {
        var hold = DispatchHold.Create(
            Guid.CreateVersion7(),
            null,
            ChannelType.Email,
            null,
            "reason",
            DateTime.UtcNow);

        var stored = hold.ToBsonDocument();

        stored.Names.ShouldBe(
            [
                "_id",
                "tenant_id",
                "app_id",
                "channel",
                "reference_type",
                "reason",
                "created_at",
                "updated_at",
            ],
            ignoreOrder: true);
        stored["channel"].AsString.ShouldBe("Email");
    }
}
