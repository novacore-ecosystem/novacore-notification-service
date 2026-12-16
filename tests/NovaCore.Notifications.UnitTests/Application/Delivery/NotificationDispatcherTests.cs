using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.UnitTests.Application.Delivery;

public sealed class NotificationDispatcherTests
{
    private readonly IDispatchStore _store = Substitute.For<IDispatchStore>();
    private readonly IDispatchProcessor _processor = Substitute.For<IDispatchProcessor>();

    [Fact]
    public async Task DispatchAsync_NewMessage_JournalsThenSends()
    {
        _store
            .TryAddAsync(
                Arg.Any<NotificationDispatch>(),
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Sut().DispatchAsync(Request());

        await _processor
            .Received(1)
            .ProcessAsync(
                Arg.Any<NotificationDispatch>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DispatchAsync_RepeatedKey_DoesNotSend()
    {
        _store
            .TryAddAsync(
                Arg.Any<NotificationDispatch>(),
                Arg.Any<CancellationToken>())
            .Returns(false);

        await Sut().DispatchAsync(Request());

        await _processor
            .DidNotReceiveWithAnyArgs()
            .ProcessAsync(default!, default);
    }

    [Fact]
    public async Task DispatchAsync_OverTheLimit_JournalsAsRejected()
    {
        _store
            .TryAddAsync(
                Arg.Any<NotificationDispatch>(),
                Arg.Any<CancellationToken>())
            .Returns(true);
        _store
            .CountRecentAsync(
                default,
                default!,
                default,
                default,
                default)
            .ReturnsForAnyArgs(10);

        await Sut().DispatchAsync(Request());

        await _store.Received(1).TryAddAsync(
            Arg.Is<NotificationDispatch>(x => x!.Status == DispatchStatus.Rejected),
            Arg.Any<CancellationToken>());
        await _processor
            .DidNotReceiveWithAnyArgs()
            .ProcessAsync(default!, default);
    }

    private NotificationDispatcher Sut()
        => new(
            _store,
            _processor,
            Substitute.For<ITenantContext>(),
            Options.Create(new DispatchSettings()),
            TimeProvider.System,
            Substitute.For<IAppLogger<NotificationDispatcher>>());

    private static DispatchRequest Request()
        => new()
        {
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "t",
            ReferenceId = "1",
        };
}
