using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Infrastructure.Delivery;

namespace NovaCore.Notifications.UnitTests.Infrastructure;

public sealed class ChannelSenderTests
{
    private readonly IPlatformMailer _mailer = Substitute.For<IPlatformMailer>();

    [Fact]
    public async Task Email_TenantSender_OverridesTheDefault()
    {
        _mailer
            .SendAsync(default!, default)
            .ReturnsForAnyArgs(new MailOutcome(true));
        var settings = new Dictionary<string, string>
        {
            ["senderEmail"] = "shop@tenant.test",
        };

        await Sender().SendAsync(Dispatch(), settings);

        await _mailer.Received(1).SendAsync(
            Arg.Is<OutgoingMail>(x => x!.SenderEmail == "shop@tenant.test"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Email_Refused_Throws()
    {
        _mailer
            .SendAsync(default!, default)
            .ReturnsForAnyArgs(new MailOutcome(false, Error: "quota"));
        var sender = Sender();

        var send = () => sender.SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        var error = await send.ShouldThrowAsync<InvalidOperationException>();
        error.Message.ShouldBe("quota");
    }

    [Fact]
    public async Task Email_SwitchedOff_IsSkipped()
    {
        _mailer
            .SendAsync(default!, default)
            .ReturnsForAnyArgs(new MailOutcome(false, IsDisabled: true));

        var send = () => Sender().SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        await send.ShouldNotThrowAsync();
    }

    private EmailChannelSender Sender()
        => new(
            _mailer,
            Substitute.For<IAppLogger<EmailChannelSender>>());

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
