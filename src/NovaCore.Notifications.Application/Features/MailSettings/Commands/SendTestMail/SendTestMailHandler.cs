using NovaCore.Notifications.Application.Abstractions.Delivery;

namespace NovaCore.Notifications.Application.Features.MailSettings.Commands.SendTestMail;

public sealed class SendTestMailHandler(
    IPlatformMailer mailer) : ICommandHandler<SendTestMailCommand, MailOutcome>
{
    public async Task<MailOutcome> Handle(
        SendTestMailCommand request,
        CancellationToken ct = default)
    {
        var mail = new OutgoingMail(
            request.To,
            "NovaCore test email",
            "<p>Email delivery of the platform works.</p>");

        return await mailer.SendAsync(mail, ct);
    }
}
