using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Persistence.Contexts.Dispatches;

namespace NovaCore.Notifications.UnitTests.Persistence;

public sealed class MongoDispatchStoreTests
{
    private readonly IMongoCollection<NotificationDispatch> _collection = Substitute.For<IMongoCollection<NotificationDispatch>>();

    public MongoDispatchStoreTests()
    {
        DispatchMapping.Register();
        var update = new UpdateResult.Acknowledged(
            1,
            1,
            null);
        _collection
            .UpdateManyAsync(
                default!,
                default!,
                default,
                default)
            .ReturnsForAnyArgs(update);
    }

    [Fact]
    public void Hold_SurvivesARoundTrip()
    {
        var hold = DispatchHold.Create(
            null,
            Guid.CreateVersion7(),
            ChannelType.Email,
            "order",
            "flood",
            DateTime.UtcNow);

        var stored = BsonSerializer.Deserialize<DispatchHold>(
            hold.ToBsonDocument());

        stored.Id.ShouldBe(hold.Id);
        stored.TenantId.ShouldBeNull();
        stored.AppId.ShouldBe(hold.AppId);
        stored.Channel.ShouldBe(ChannelType.Email);
    }

    [Fact]
    public async Task PauseAsync_OnlyTouchesWaitingEntriesThatMatch()
    {
        var filter = new DispatchFilter
        {
            Channel = ChannelType.Email,
        };

        await Sut().PauseAsync(filter, "flood");

        var sent = RenderedFilter();
        sent.ShouldContain("\"channel\" : \"Email\"");
        sent.ShouldContain("\"Pending\", \"Failed\"");
        sent.ShouldNotContain("Processing");
    }

    [Fact]
    public async Task ResumeAsync_OnlyTouchesPausedEntries()
    {
        await Sut().ResumeAsync(new DispatchFilter());

        RenderedFilter().ShouldContain("\"status\" : \"Paused\"");
    }

    private MongoDispatchStore Sut()
        => new(_collection, TimeProvider.System);

    private string RenderedFilter()
    {
        var call = _collection
            .ReceivedCalls()
            .Single(x => x.GetMethodInfo().Name == nameof(IMongoCollection<NotificationDispatch>.UpdateManyAsync));
        var filter = (FilterDefinition<NotificationDispatch>)call.GetArguments()[0]!;
        var registry = BsonSerializer.SerializerRegistry;
        var arguments = new RenderArgs<NotificationDispatch>(
            registry.GetSerializer<NotificationDispatch>(),
            registry);

        return filter.Render(arguments).ToJson();
    }
}
