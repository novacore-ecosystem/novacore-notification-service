using NovaCore.Notifications.Domain.UserNotifications;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.UserNotifications;

public interface IUserNotificationReadService
{
    /// <summary>
    /// Finds an entry.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <returns>The entry, or null when absent</returns>
    Task<UserNotification?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the entries of a user that are shown, newest first.
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="beforeId">Last id of the previous page</param>
    /// <param name="take">Maximum number</param>
    /// <returns>A collection of entries</returns>
    Task<IReadOnlyList<UserNotification>> ListAsync(
        Guid userId,
        Guid? beforeId,
        int take,
        CancellationToken ct = default);

    /// <summary>
    /// Counts the unread entries of a user that are shown.
    /// </summary>
    /// <param name="userId">User</param>
    /// <returns>The count</returns>
    Task<int> CountUnreadAsync(
        Guid userId,
        CancellationToken ct = default);
}
