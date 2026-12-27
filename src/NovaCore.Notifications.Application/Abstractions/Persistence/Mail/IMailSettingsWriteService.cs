using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Mail;

public interface IMailSettingsWriteService
{
    /// <summary>
    /// Saves new settings
    /// </summary>
    /// <param name="settings">Settings</param>
    Task AddAsync(
        PlatformMailSettings settings,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the delivery settings
    /// </summary>
    /// <param name="id">Settings id</param>
    /// <param name="isEnabled">Is enabled</param>
    /// <param name="senderEmail">Sender address</param>
    /// <param name="senderName">Sender name</param>
    /// <param name="encryptedApiKey">New key, or null to keep the stored one</param>
    Task UpdateAsync(
        Guid id,
        bool isEnabled,
        string senderEmail,
        string senderName,
        string? encryptedApiKey,
        CancellationToken ct = default);
}
