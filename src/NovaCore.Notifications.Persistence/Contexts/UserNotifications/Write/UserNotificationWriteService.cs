using NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.Enums;
using NovaCore.Notifications.Persistence.Contexts.UserNotifications.Repositories;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.Persistence.Contexts.UserNotifications.Write;

public sealed class UserNotificationWriteService(
    IUserNotificationRepository repository,
    NotificationDbContext context,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IUserNotificationWriteService, IPersistenceService
{
    public async Task AddAsync(
        UserNotification notification,
        CancellationToken ct = default)
    {
        await repository.AddAsync(notification, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task MarkReadAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        await repository.UpdateAsync(
            id,
            notification => notification.MarkRead(now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task MarkAllReadAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var unread = await context.UserNotifications
            .Where(x => x.UserId == userId && x.Status == NotificationStatus.Unread)
            .ToListAsync(ct);

        foreach (var notification in unread)
            notification.MarkRead(now);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            notification => notification.Archive(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
