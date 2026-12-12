using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Groups.Repositories;

public sealed class GroupRepo(NotificationDbContext context)
    : NotificationBaseRepository<NotificationGroup>(context), IGroupRepository
{
}
