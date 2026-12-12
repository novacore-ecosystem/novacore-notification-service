using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.UserNotifications.Repositories;

public sealed class UserNotificationRepo(NotificationDbContext context)
    : NotificationBaseRepository<UserNotification>(context), IUserNotificationRepository
{
}
