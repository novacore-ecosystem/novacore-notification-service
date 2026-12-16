using NovaCore.BuildingBlock.Infrastructure.Mail.Abstractions;
using NovaCore.BuildingBlock.Infrastructure.Mail.Models;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;
using NovaCore.Notifications.Infrastructure.Delivery;

namespace NovaCore.Notifications.UnitTests.Infrastructure;

public sealed class ChannelSenderTests
{
    private readonly IEmailSender _emailSender = Substitute.For<IEmailSender>();

    [Fact]
    public async Task Email_TenantSender_OverridesTheDefault()
    {
        _emailSender
            .SendAsync(default!, default)
            .ReturnsForAnyArgs(EmailResult.Success());
        var settings = new Dictionary<string, string>
        {
            ["senderEmail"] = "shop@tenant.test",
        };

        await new EmailChannelSender(_emailSender).SendAsync(
            Dispatch(),
            settings);

        await _emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(x => x!.From!.Address == "shop@tenant.test"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Email_Refused_Throws()
    {
        _emailSender
            .SendAsync(default!, default)
            .ReturnsForAnyArgs(EmailResult.Failure("quota"));
        var sender = new EmailChannelSender(_emailSender);

        var send = () => sender.SendAsync(
            Dispatch(),
            new Dictionary<string, string>());

        var error = await send.ShouldThrowAsync<InvalidOperationException>();
        error.Message.ShouldBe("quota");
    }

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
