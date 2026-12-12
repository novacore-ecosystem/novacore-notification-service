namespace NovaCore.Notifications.Application.Features.Rules.Commands.UpdateRule;

public sealed record UpdateRuleCommand(
    Guid Id,
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets) : ICommand;
