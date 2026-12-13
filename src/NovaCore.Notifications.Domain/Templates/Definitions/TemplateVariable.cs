namespace NovaCore.Notifications.Domain.Templates.Definitions;

public sealed record TemplateVariable(
    string Key,
    string Description,
    bool IsRequired);
