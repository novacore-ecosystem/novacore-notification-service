using NovaCore.Notifications.Domain.Groups;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Groups;

public interface INotificationGroupWriteService
{
    /// <summary>
    /// Saves a new group.
    /// </summary>
    /// <param name="group">Group</param>
    Task AddAsync(
        NotificationGroup group,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the name and audience.
    /// </summary>
    /// <param name="id">Group id</param>
    /// <param name="change">New definition</param>
    Task UpdateDefinitionAsync(
        Guid id,
        NotificationGroup change,
        CancellationToken ct = default);

    /// <summary>
    /// Allows campaigns to use a group.
    /// </summary>
    /// <param name="id">Group id</param>
    Task EnableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Keeps campaigns from using a group.
    /// </summary>
    /// <param name="id">Group id</param>
    Task DisableAsync(
        Guid id,
        CancellationToken ct = default);
}
