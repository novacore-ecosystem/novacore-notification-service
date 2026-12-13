using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Domain.Groups.Enums;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.Recipients.Read;

public sealed class RecipientReadService(NotificationDbContext context)
    : IRecipientReadService, IPersistenceService
{
    public async Task<Recipient?> FindAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await context.Recipients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, ct);
    }

    public async Task<IReadOnlyList<Recipient>> ListByGroupAsync(
        NotificationGroup group,
        Guid? afterId,
        int batchSize,
        CancellationToken ct = default)
    {
        var audience = InAudience(context.Recipients.AsNoTracking(), group);

        return await audience
            .Where(x => afterId == null || x.Id.CompareTo(afterId.Value) > 0)
            .OrderBy(x => x.Id)
            .Take(batchSize)
            .ToListAsync(ct);
    }

    /// <summary>
    /// Narrows recipients to the audience of a group.
    /// </summary>
    /// <param name="query">Recipients</param>
    /// <param name="group">Group</param>
    /// <returns>The narrowed query</returns>
    private static IQueryable<Recipient> InAudience(
        IQueryable<Recipient> query,
        NotificationGroup group)
    {
        var roles = group.Roles;
        var userIds = group.UserIds;

        return group.AudienceType switch
        {
            AudienceType.Roles => query.Where(x => x.Roles.Any(role => roles.Contains(role))),
            AudienceType.SpecificUsers => query.Where(x => userIds.Contains(x.Id)),
            _ => query,
        };
    }
}
