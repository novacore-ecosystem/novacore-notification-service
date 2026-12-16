using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Domain.Channels;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.UnitTests.Application.Delivery;

public sealed class DispatchProcessorTests
{
    private readonly IChannelSender _sender = Substitute.For<IChannelSender>();
    private readonly INotificationChannelReadService _channels = Substitute.For<INotificationChannelReadService>();
    private readonly IDispatchStore _store = Substitute.For<IDispatchStore>();
    private readonly IDispatchHoldStore _holds = Substitute.For<IDispatchHoldStore>();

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
        await _store
            .Received(1)
            .UpdateAsync(dispatch, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessAsync_SenderThrows_SchedulesRetry()
    {
        _sender
            .SendAsync(default!, default!, default)
            .ReturnsForAnyArgs(
                Task.FromException(new InvalidOperationException("down")));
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
        _channels
            .FindForSendingAsync(
                ChannelType.Email,
                null,
                Arg.Any<CancellationToken>())
            .Returns(channel);
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Rejected);
        await _sender
            .DidNotReceiveWithAnyArgs()
            .SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task ProcessAsync_MessageOfAnApp_SendsWithThatAppsSettings()
    {
        var appId = Guid.CreateVersion7();
        var settings = new Dictionary<string, string>
        {
            ["senderEmail"] = "shop@acme.test",
        };
        var channel = NotificationChannel.Create(
            ChannelType.Email,
            appId,
            "Shop",
            settings);
        _channels
            .FindForSendingAsync(
                ChannelType.Email,
                appId,
                Arg.Any<CancellationToken>())
            .Returns(channel);
        var dispatch = Dispatch(appId);

        await Sut().ProcessAsync(dispatch);

        await _sender.Received(1).SendAsync(
            dispatch,
            Arg.Is<IReadOnlyDictionary<string, string>>(x => x!["senderEmail"] == "shop@acme.test"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessAsync_HeldMessage_IsPausedWithoutSending()
    {
        Hold();
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Paused);
        await _sender
            .DidNotReceiveWithAnyArgs()
            .SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task ForceAsync_HeldMessage_IsSent()
    {
        Hold();
        var dispatch = Dispatch();

        await Sut().ForceAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Sent);
    }

    [Fact]
    public async Task ProcessAsync_UnsupportedChannel_Rejects()
    {
        _sender.Channel.Returns(ChannelType.Telegram);
        var dispatch = Dispatch();

        await Sut().ProcessAsync(dispatch);

        dispatch.Status.ShouldBe(DispatchStatus.Rejected);
    }

    private void Hold()
    {
        var hold = DispatchHold.Create(
            null,
            null,
            null,
            null,
            "flood",
            DateTime.UtcNow);
        _holds.ListAsync(Arg.Any<CancellationToken>()).Returns([hold]);
    }

    private DispatchProcessor Sut()
        => new(
            [_sender],
            _channels,
            _store,
            _holds,
            Options.Create(new DispatchSettings()),
            TimeProvider.System,
            Substitute.For<IAppLogger<DispatchProcessor>>());

    private static NotificationDispatch Dispatch(Guid? appId = null)
    {
        var message = new DispatchMessage
        {
            AppId = appId,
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
