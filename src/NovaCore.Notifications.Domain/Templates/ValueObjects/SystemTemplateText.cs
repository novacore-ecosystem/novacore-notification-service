namespace NovaCore.Notifications.Domain.Templates.ValueObjects;

public sealed record SystemTemplateText(
    string LanguageCode,
    string Subject,
    string Body);
