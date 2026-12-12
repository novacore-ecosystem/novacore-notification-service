namespace NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;

public sealed record CreateRuleCommand(
    string Name,
    string? Description,
    string EventType,
    NotificationTarget[] Targets) : ICommand<Guid>;
