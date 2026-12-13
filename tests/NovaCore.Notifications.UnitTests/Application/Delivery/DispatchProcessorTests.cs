using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.UnitTests.Application.Delivery;

public sealed class DispatchProcessorTests
{
    private readonly IChannelSender _sender = Substitute.For<IChannelSender>();
    private readonly INotificationChannelReadService _channels = Substitute.For<INotificationChannelReadService>();
    private readonly IDispatchStore _store = Substitute.For<IDispatchStore>();

    public DispatchProcessorTests()
    {
        _sender.Channel.Returns(ChannelType.Email);
    }

    [Fact]
    public async Task ProcessAsync_Accepted_MarksSent()
    {
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Sent);
        await _store.Received(1).UpdateAsync(dispatch, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessAsync_SenderThrows_SchedulesRetry()
    {
        _sender.SendAsync(default!, default!, default).ReturnsForAnyArgs(Task.FromException(new InvalidOperationException("down")));
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Failed);
        dispatch.LastError.ShouldBe("down");
    }

    [Fact]
    public async Task ProcessAsync_DisabledChannel_DoesNotSend()
    {
        var channel = NotificationChannel.Create(
            ChannelType.Email,
            null,
            "Email",
            new Dictionary<string, string>());
        channel.Disable();
        _channels.FindForSendingAsync(ChannelType.Email, null, Arg.Any<CancellationToken>()).Returns(channel);
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Failed);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task ProcessAsync_UnsupportedChannel_Rejects()
    {
        _sender.Channel.Returns(ChannelType.Telegram);
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Rejected);
    }

    private DispatchProcessor Sut()
        => new(
            [_sender],
            _channels,
            _store,
            Options.Create(new DispatchSettings()),
            TimeProvider.System,
            Substitute.For<IAppLogger<DispatchProcessor>>());

    private static NotificationDispatch Dispatch()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "t",
            ReferenceId = "1",
        };

        return NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }
}
