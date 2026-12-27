namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Sends email through the platform mailer; a tenant may set its own sender address
/// </summary>
public sealed class EmailChannelSender(
    IPlatformMailer mailer,
    IAppLogger<EmailChannelSender> logger) : IChannelSender
{
    public ChannelType Channel => ChannelType.Email;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var mail = new OutgoingMail(
            dispatch.Recipient,
            dispatch.Subject,
            dispatch.Body,
            settings.GetValueOrDefault("senderEmail"),
            settings.GetValueOrDefault("senderName"));

        var outcome = await mailer.SendAsync(mail, ct);
        if (outcome.IsDisabled)
        {
            logger.Information(
                "Mail is disabled, not sent: dispatch {DispatchId} to {Recipient}",
                dispatch.Id,
                dispatch.Recipient);
            return;
        }

        if (!outcome.IsSent)
            throw new InvalidOperationException(
                outcome.Error ?? "The mail provider refused the message.");
    }
}
