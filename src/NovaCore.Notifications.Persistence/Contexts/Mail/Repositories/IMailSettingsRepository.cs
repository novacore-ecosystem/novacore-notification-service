using NovaCore.Notifications.Domain.Mail;

namespace NovaCore.Notifications.Persistence.Contexts.Mail.Repositories;

public interface IMailSettingsRepository : IRepository<PlatformMailSettings, Guid>
{
}
