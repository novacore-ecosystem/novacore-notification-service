using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.Enums;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.UserNotifications.Read;

public sealed class UserNotificationReadService(
    NotificationDbContext context,
    TimeProvider timeProvider) : IUserNotificationReadService, IPersistenceService
{
    public async Task<UserNotification?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.UserNotifications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<UserNotification>> ListAsync(
        Guid userId,
        Guid? beforeId,
        int take,
        CancellationToken ct = default)
    {
        return await Shown(userId)
            .Where(x => beforeId == null || x.Id.CompareTo(beforeId.Value) < 0)
            .OrderByDescending(x => x.Id)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<int> CountUnreadAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await Shown(userId)
            .CountAsync(x => x.Status == NotificationStatus.Unread, ct);
    }

    /// <summary>
    /// Entries of a user that are neither archived nor expired.
    /// </summary>
    /// <param name="userId">User</param>
    /// <returns>The query</returns>
    private IQueryable<UserNotification> Shown(Guid userId)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        return context.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Status != NotificationStatus.Archived)
            .Where(x => x.ExpiresAt == null || x.ExpiresAt > now);
    }
}
