namespace NovaCore.Notifications.Domain.Templates;

public sealed class NotificationTemplateTranslation
{
    /// <summary>Longest subject.</summary>
    public const int MaxSubjectLength = 300;

    /// <summary>Language of this text.</summary>
    public string LanguageCode { get; private set; } = string.Empty;
    /// <summary>Subject or title.</summary>
    public string Subject { get; private set; } = string.Empty;
    /// <summary>Body with placeholders.</summary>
    public string Body { get; private set; } = string.Empty;

    private NotificationTemplateTranslation()
    {
    }

    /// <summary>
    /// Creates the text of one language.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="subject">Subject</param>
    /// <param name="body">Body</param>
    /// <returns>The translation</returns>
    public static NotificationTemplateTranslation Create(
        string languageCode,
        string subject,
        string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            throw ExceptionFactory.RequiredField("Template body cannot be empty.");

        var language = Guard.Required(
            languageCode,
            10,
            "Language");

        return new NotificationTemplateTranslation
        {
            LanguageCode = language.ToLowerInvariant(),
            Subject = Guard.Required(
                subject,
                MaxSubjectLength,
                "Subject"),
            Body = body,
        };
    }
}
