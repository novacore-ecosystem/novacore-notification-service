namespace NovaCore.Notifications.Domain.Templates.ValueObjects;

public sealed record TemplateVariable(
    string Key,
    string Description,
    bool IsRequired);
