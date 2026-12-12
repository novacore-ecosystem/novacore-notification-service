using NovaCore.Notifications.Domain.Groups;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Groups;

public interface INotificationGroupReadService
{
    /// <summary>
    /// Finds a group.
    /// </summary>
    /// <param name="id">Group id</param>
    /// <returns>The group, or null when absent</returns>
    Task<NotificationGroup?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Lists groups by name.
    /// </summary>
    /// <param name="page">Page</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of groups</returns>
    Task<PaginatedResult<NotificationGroup>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default);
}
