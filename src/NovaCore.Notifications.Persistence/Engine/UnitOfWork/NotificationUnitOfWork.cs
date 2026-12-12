using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Notifications.Persistence.Engine.UnitOfWork;

public sealed class NotificationUnitOfWork(NotificationDbContext context)
    : PostgreSqlUnitOfWork<NotificationDbContext>(context), IUnitOfWork
{
}
