using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Rules;

public interface INotificationRuleReadService
{
    /// <summary>
    /// Finds a rule.
    /// </summary>
    /// <param name="id">Rule id</param>
    /// <returns>The rule, or null when absent</returns>
    Task<NotificationRule?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the enabled rules of an event.
    /// </summary>
    /// <param name="eventType">Event type</param>
    /// <returns>A collection of rules</returns>
    Task<IReadOnlyList<NotificationRule>> FindByEventAsync(
        string eventType,
        CancellationToken ct = default);

    /// <summary>
    /// Lists rules by name.
    /// </summary>
    /// <param name="page">Page</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of rules</returns>
    Task<PaginatedResult<NotificationRule>> ListAsync(
        int page,
        int pageSize,
        CancellationToken ct = default);
}
