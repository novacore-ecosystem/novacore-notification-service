using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Templates.Repositories;

public sealed class TemplateRepo(NotificationDbContext context)
    : NotificationBaseRepository<NotificationTemplate>(context), ITemplateRepository
{
}
