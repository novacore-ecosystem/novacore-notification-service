namespace NovaCore.Notifications.Application.Abstractions.Delivery;

public interface IPlatformMailer
{
    /// <summary>
    /// Sends an email with the delivery settings of the platform
    /// </summary>
    /// <param name="mail">Mail</param>
    /// <returns>What happened</returns>
    Task<MailOutcome> SendAsync(
        OutgoingMail mail,
        CancellationToken ct = default);
}

public sealed record OutgoingMail(
    string To,
    string Subject,
    string HtmlBody,
    string? SenderEmail = null,
    string? SenderName = null);

public sealed record MailOutcome(
    bool IsSent,
    bool IsDisabled = false,
    string? Error = null);
