using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Recipients.Repositories;

public sealed class RecipientRepo(NotificationDbContext context)
    : NotificationBaseRepository<Recipient>(context), IRecipientRepository
{
}
