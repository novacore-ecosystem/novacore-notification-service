using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Persistence.Contexts.Mail.Repositories;

public sealed class MailSettingsRepo(NotificationDbContext context)
    : NotificationBaseRepository<PlatformMailSettings>(context), IMailSettingsRepository
{
}
