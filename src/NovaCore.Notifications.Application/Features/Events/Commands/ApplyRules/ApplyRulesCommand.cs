namespace NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;

public sealed record ApplyRulesCommand(
    string EventType,
    Dictionary<string, string> Variables,
    string RequestId) : ICommand;
