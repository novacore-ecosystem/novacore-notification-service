namespace NovaCore.Notifications.Domain.Templates;

public sealed record SystemTemplateText(
    string LanguageCode,
    string Subject,
    string Body);
