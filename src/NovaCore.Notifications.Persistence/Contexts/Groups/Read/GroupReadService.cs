using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Groups.Read;

public sealed class GroupReadService(NotificationDbContext context)
    : INotificationGroupReadService, IPersistenceService
{
    public async Task<NotificationGroup?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Groups
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<PaginatedResult<NotificationGroup>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        return await context.Groups
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
    }
}
