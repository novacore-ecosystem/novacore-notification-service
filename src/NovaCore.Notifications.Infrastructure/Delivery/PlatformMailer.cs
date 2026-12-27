using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Infrastructure.Mail.Abstractions;
using NovaCore.BuildingBlock.Infrastructure.Mail.Models;
using NovaCore.BuildingBlock.Infrastructure.Mail.Options;
using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Sends email with the settings an operator saved, else with those of the configuration
/// </summary>
/// <remarks>
/// Saved settings live in the host database, whatever tenant is sending. They are read for every mail, so a change applies without a restart.
/// </remarks>
public sealed class PlatformMailer(
    ITenantRunner tenantRunner,
    IEmailSenderFactory senderFactory,
    ISecretProtector secretProtector,
    IConfiguration configuration) : IPlatformMailer
{
    public async Task<MailOutcome> SendAsync(
        OutgoingMail mail,
        CancellationToken ct = default)
    {
        var options = await ResolveOptionsAsync(ct);
        if (options is null)
            return new MailOutcome(false, IsDisabled: true);

        var message = new EmailMessage
        {
            Subject = mail.Subject,
            HtmlBody = mail.HtmlBody,
            To = [new EmailAddress(mail.To)],
            From = string.IsNullOrWhiteSpace(mail.SenderEmail)
                ? null
                : new EmailAddress(mail.SenderEmail, mail.SenderName),
        };

        var result = await senderFactory
            .Create(options)
            .SendAsync(message, ct);

        return new MailOutcome(result.IsSuccess, Error: result.Error);
    }

    /// <summary>
    /// Picks the delivery settings in force
    /// </summary>
    /// <returns>Provider options, or null while email is switched off</returns>
    private async Task<ResendMailOptions?> ResolveOptionsAsync(
        CancellationToken ct)
    {
        PlatformMailSettings? saved = null;
        await tenantRunner.RunAsync(
            null,
            async (scope, token) => saved = await scope
                .GetRequiredService<IMailSettingsReadService>()
                .FindAsync(token),
            ct);

        if (saved is null)
            return FromConfiguration();

        if (!saved.IsEnabled) return null;

        return new ResendMailOptions
        {
            ApiKey = secretProtector.Unprotect(saved.EncryptedApiKey),
            SenderEmail = saved.SenderEmail,
            SenderName = saved.SenderName,
        };
    }

    private ResendMailOptions? FromConfiguration()
        => configuration.GetValue("Mail:Enabled", false)
            ? new ResendMailOptions
            {
                ApiKey = configuration["Mail:ApiKey"] ?? string.Empty,
                SenderEmail = configuration["Mail:SenderEmail"] ?? string.Empty,
                SenderName = configuration["Mail:SenderName"] ?? string.Empty,
            }
            : null;
}
