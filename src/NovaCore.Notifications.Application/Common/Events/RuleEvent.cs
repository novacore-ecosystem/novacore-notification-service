namespace NovaCore.Notifications.Application.Common.Events;

public sealed record RuleEvent(
    string EventType,
    string[] Variables);
