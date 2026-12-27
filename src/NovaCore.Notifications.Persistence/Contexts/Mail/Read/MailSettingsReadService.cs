using NovaCore.Notifications.Application.Abstractions.Persistence.Mail;
using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Persistence.Contexts.Mail.Read;

public sealed class MailSettingsReadService(NotificationDbContext context)
    : IMailSettingsReadService, IPersistenceService
{
    public async Task<PlatformMailSettings?> FindAsync(
        CancellationToken ct = default)
    {
        return await context.MailSettings
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct);
    }
}
