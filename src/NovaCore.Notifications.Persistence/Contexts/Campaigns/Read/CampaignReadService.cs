using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Campaigns.Read;

public sealed class CampaignReadService(NotificationDbContext context)
    : INotificationCampaignReadService, IPersistenceService
{
    public async Task<NotificationCampaign?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Campaigns
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<Guid>> FindDueIdsAsync(
        DateTime now,
        CancellationToken ct = default)
    {
        return await context.Campaigns
            .Where(x => x.Status == CampaignStatus.Active && x.NextExecutionAt <= now)
            .OrderBy(x => x.NextExecutionAt)
            .Select(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResult<NotificationCampaign>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        return await context.Campaigns
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
    }
}
