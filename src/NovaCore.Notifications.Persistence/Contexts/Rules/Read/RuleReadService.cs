using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Rules.Read;

public sealed class RuleReadService(NotificationDbContext context)
    : INotificationRuleReadService, IPersistenceService
{
    public async Task<NotificationRule?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Rules
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<NotificationRule>> FindByEventAsync(
        string eventType,
        CancellationToken ct = default)
    {
        return await context.Rules
            .AsNoTracking()
            .Where(x => x.EventType == eventType && x.IsEnabled)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResult<NotificationRule>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        return await context.Rules
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
    }
}
