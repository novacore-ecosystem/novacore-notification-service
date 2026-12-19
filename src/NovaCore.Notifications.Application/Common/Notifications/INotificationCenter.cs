using NovaCore.Notifications.Domain.UserNotifications;
using NovaCore.Notifications.Domain.UserNotifications.ValueObjects;

namespace NovaCore.Notifications.Application.Common.Notifications;

public interface INotificationCenter
{
    /// <summary>
    /// Adds an entry for a user and pushes it to their open connections
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="content">Content</param>
    /// <returns>Id of the entry</returns>
    Task<Guid> NotifyAsync(
        Guid userId,
        UserNotificationContent content,
        CancellationToken ct = default);
}
