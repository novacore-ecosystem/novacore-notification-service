using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Abstractions.Persistence.Rules;

public interface INotificationRuleWriteService
{
    /// <summary>
    /// Saves a new rule.
    /// </summary>
    /// <param name="rule">Rule</param>
    Task AddAsync(
        NotificationRule rule,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the definition.
    /// </summary>
    /// <param name="id">Rule id</param>
    /// <param name="change">New definition</param>
    Task UpdateDefinitionAsync(
        Guid id,
        NotificationRule change,
        CancellationToken ct = default);

    /// <summary>
    /// Lets a rule fire.
    /// </summary>
    /// <param name="id">Rule id</param>
    Task EnableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Keeps a rule from firing.
    /// </summary>
    /// <param name="id">Rule id</param>
    Task DisableAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a rule.
    /// </summary>
    /// <param name="id">Rule id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);
}
