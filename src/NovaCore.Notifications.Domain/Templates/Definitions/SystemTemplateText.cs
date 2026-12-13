namespace NovaCore.Notifications.Domain.Templates.Definitions;

public sealed record SystemTemplateText(
    string LanguageCode,
    string Subject,
    string Body);
