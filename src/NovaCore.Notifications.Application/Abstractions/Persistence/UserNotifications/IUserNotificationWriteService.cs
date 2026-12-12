using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;

public interface IUserNotificationWriteService
{
    /// <summary>
    /// Saves a new entry.
    /// </summary>
    /// <param name="notification">Entry</param>
    Task AddAsync(
        UserNotification notification,
        CancellationToken ct = default);

    /// <summary>
    /// Marks an entry as seen.
    /// </summary>
    /// <param name="id">Entry id</param>
    Task MarkReadAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks every unread entry of a user as seen.
    /// </summary>
    /// <param name="userId">User</param>
    Task MarkAllReadAsync(
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Hides an entry.
    /// </summary>
    /// <param name="id">Entry id</param>
    Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default);
}
