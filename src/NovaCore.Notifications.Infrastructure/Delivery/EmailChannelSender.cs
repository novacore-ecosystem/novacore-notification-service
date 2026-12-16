using NovaCore.BuildingBlock.Infrastructure.Mail.Abstractions;
using NovaCore.BuildingBlock.Infrastructure.Mail.Models;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Sends email through the mail provider; a tenant may set its own sender address
/// </summary>
public sealed class EmailChannelSender(
    IEmailSender emailSender) : IChannelSender
{
    public ChannelType Channel => ChannelType.Email;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var message = new EmailMessage
        {
            Subject = dispatch.Subject,
            HtmlBody = dispatch.Body,
            To = [new EmailAddress(dispatch.Recipient)],
            From = ToSender(settings),
        };

        var result = await emailSender.SendAsync(message, ct);
        if (!result.IsSuccess)
            throw new InvalidOperationException(
                result.Error ?? "The mail provider refused the message.");
    }

    /// <summary>
    /// Reads the tenant's sender address
    /// </summary>
    /// <param name="settings">Channel settings</param>
    /// <returns>The address, or null to use the service default</returns>
    private static EmailAddress? ToSender(
        IReadOnlyDictionary<string, string> settings)
    {
        var address = settings.GetValueOrDefault("senderEmail");

        return string.IsNullOrWhiteSpace(address)
            ? null
            : new EmailAddress(
                address,
                settings.GetValueOrDefault("senderName"));
    }
}
