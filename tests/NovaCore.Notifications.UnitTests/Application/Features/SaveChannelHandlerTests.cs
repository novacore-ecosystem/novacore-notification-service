using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;
using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class SaveChannelHandlerTests
{
    private readonly INotificationChannelReadService _reads = Substitute.For<INotificationChannelReadService>();
    private readonly INotificationChannelWriteService _writes = Substitute.For<INotificationChannelWriteService>();

    [Fact]
    public async Task Handle_MaskedSecret_KeepsTheStoredValue()
    {
        var stored = NotificationChannel.Create(
            ChannelType.Telegram,
            null,
            "Bot",
            new Dictionary<string, string>
            {
                ["botToken"] = "real",
            });
        _reads
            .FindAsync(
                ChannelType.Telegram,
                null,
                Arg.Any<CancellationToken>())
            .Returns(stored);
        var command = new SaveChannelCommand(
            ChannelType.Telegram,
            null,
            "Bot",
            new Dictionary<string, string>
            {
                ["botToken"] = ChannelDto.Mask,
            });

        await new SaveChannelHandler(_reads, _writes).Handle(command);

        await _writes.Received(1).UpdateSettingsAsync(
            stored.Id,
            "Bot",
            Arg.Is<IReadOnlyDictionary<string, string>>(x => x!["botToken"] == "real"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void From_Secret_IsMasked()
    {
        var channel = NotificationChannel.Create(
            ChannelType.Telegram,
            null,
            "Bot",
            new Dictionary<string, string>
            {
                ["botToken"] = "real",
            });

        ChannelDto.From(channel).Settings["botToken"].ShouldBe(ChannelDto.Mask);
    }
}
