using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.Domain.ValueObjects;

/// <summary>
/// One channel and template a rule or campaign sends through
/// </summary>
public sealed record NotificationTarget
{
    /// <summary>Channel to send through</summary>
    public required ChannelType Channel { get; init; }
    /// <summary>Template to render</summary>
    public required Guid TemplateId { get; init; }
    /// <summary>Importance of what is sent</summary>
    public NotificationPriority Priority { get; init; } = NotificationPriority.Normal;
    /// <summary>Whether the target is used</summary>
    public bool IsEnabled { get; init; } = true;

    /// <summary>
    /// Checks a target list: at least one, a template on each, no channel and template twice
    /// </summary>
    /// <param name="targets">Targets</param>
    /// <returns>A copy of the list</returns>
    public static List<NotificationTarget> Validate(
        IEnumerable<NotificationTarget> targets)
    {
        List<NotificationTarget> list = [.. targets];

        if (list.Count == 0)
            throw ExceptionFactory.EmptyCollection("At least one target is required.");

        if (list.Any(x => x.TemplateId == Guid.Empty))
            throw ExceptionFactory.RequiredField("Every target needs a template.");

        var distinctCount = list
            .Select(x => (x.Channel, x.TemplateId))
            .Distinct()
            .Count();
        if (distinctCount != list.Count)
            throw ExceptionFactory.Duplicate("A channel and template pair can be listed once.");

        return list;
    }
}
