namespace NovaCore.Notifications.Domain.Rules;

public sealed class NotificationRule : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest event type.</summary>
    public const int MaxEventTypeLength = 200;

    /// <summary>Name shown to operators.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the rule is for.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Event that fires the rule.</summary>
    public string EventType { get; private set; } = string.Empty;
    /// <summary>Whether the rule fires.</summary>
    public bool IsEnabled { get; private set; }
    /// <summary>What is sent when it fires.</summary>
    public List<NotificationTarget> Targets { get; private set; } = [];

    private NotificationRule()
    {
    }

    #region Definition

    // Which event is watched and what it sends.

    /// <summary>
    /// Creates an enabled rule.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="eventType">Event type</param>
    /// <param name="targets">Targets</param>
    /// <returns>The rule</returns>
    public static NotificationRule Create(
        string name,
        string? description,
        string eventType,
        IEnumerable<NotificationTarget> targets)
    {
        var rule = new NotificationRule
        {
            Id = Guid.CreateVersion7(),
            IsEnabled = true,
        };
        rule.Update(
            name,
            description,
            eventType,
            targets);

        return rule;
    }

    /// <summary>
    /// Replaces the whole definition.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="eventType">Event type</param>
    /// <param name="targets">Targets</param>
    public void Update(
        string name,
        string? description,
        string eventType,
        IEnumerable<NotificationTarget> targets)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = description?.Trim() ?? string.Empty;
        EventType = Guard.Required(
            eventType,
            MaxEventTypeLength,
            "Event type");
        Targets = NotificationTarget.Validate(targets);
    }

    #endregion

    #region Availability

    // Switching the rule on and off.

    /// <summary>
    /// Lets the rule fire.
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
    }

    /// <summary>
    /// Keeps the rule from firing.
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
    }

    #endregion
}
