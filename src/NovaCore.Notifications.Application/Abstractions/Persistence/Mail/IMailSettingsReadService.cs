using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Mail;

public interface IMailSettingsReadService
{
    /// <summary>
    /// Finds the saved settings
    /// </summary>
    /// <returns>The settings, or null when never saved</returns>
    Task<PlatformMailSettings?> FindAsync(CancellationToken ct = default);
}
