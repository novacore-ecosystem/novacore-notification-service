using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Rules.Repositories;

public sealed class RuleRepo(NotificationDbContext context)
    : NotificationBaseRepository<NotificationRule>(context), IRuleRepository
{
}
