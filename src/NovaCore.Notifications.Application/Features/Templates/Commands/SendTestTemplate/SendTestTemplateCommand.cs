namespace NovaCore.Notifications.Application.Features.Templates.Commands.SendTestTemplate;

public sealed record SendTestTemplateCommand(
    Guid Id,
    string Recipient,
    string? Language,
    Dictionary<string, string>? Variables) : ICommand;
