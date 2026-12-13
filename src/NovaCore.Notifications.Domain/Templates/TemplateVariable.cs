namespace NovaCore.Notifications.Domain.Templates;

public sealed record TemplateVariable(
    string Key,
    string Description,
    bool IsRequired);
