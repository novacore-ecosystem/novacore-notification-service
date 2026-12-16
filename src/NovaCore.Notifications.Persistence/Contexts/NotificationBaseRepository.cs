using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts;

public abstract class NotificationBaseRepository<TEntity>(
    NotificationDbContext context)
    : EntityGenericRepository<NotificationDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
