using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.Application.Features.Rules.DTOs;

public sealed record RuleDto(
    Guid Id,
    string Name,
    string Description,
    string EventType,
    bool IsEnabled,
    NotificationTarget[] Targets)
{
    /// <summary>
    /// Maps a rule.
    /// </summary>
    /// <param name="rule">Rule</param>
    /// <returns>The DTO</returns>
    public static RuleDto From(NotificationRule rule)
        => new(
            rule.Id,
            rule.Name,
            rule.Description,
            rule.EventType,
            rule.IsEnabled,
            [.. rule.Targets]);
}
