namespace NovaCore.Notifications.Domain.Templates;

public sealed class NotificationTemplate : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest template code.</summary>
    public const int MaxCodeLength = 100;
    /// <summary>Longest template name.</summary>
    public const int MaxNameLength = 200;

    /// <summary>Code callers use to pick the template.</summary>
    public string Code { get; private set; } = string.Empty;
    /// <summary>Name shown to operators.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Channel the text is written for.</summary>
    public ChannelType Channel { get; private set; }
    /// <summary>App the template overrides for; null applies to every app.</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Whether the template is used.</summary>
    public bool IsEnabled { get; private set; }
    /// <summary>Text per language.</summary>
    public List<NotificationTemplateTranslation> Translations { get; private set; } = [];

    private NotificationTemplate()
    {
    }

    #region Lifecycle

    // Creating a template and switching it on or off.

    /// <summary>
    /// Creates an enabled template.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="channel">Channel</param>
    /// <param name="appId">App override</param>
    /// <param name="translations">Text per language</param>
    /// <returns>The template</returns>
    public static NotificationTemplate Create(
        string code,
        string name,
        ChannelType channel,
        Guid? appId,
        IEnumerable<NotificationTemplateTranslation> translations)
    {
        var normalized = Guard.Required(
            code,
            MaxCodeLength,
            "Code");
        var template = new NotificationTemplate
        {
            Id = Guid.CreateVersion7(),
            Code = normalized.ToLowerInvariant(),
            Channel = channel,
            AppId = appId,
            IsEnabled = true,
        };
        template.Update(name, translations);

        return template;
    }

    /// <summary>
    /// Switches the template on.
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
    }

    /// <summary>
    /// Switches the template off.
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
    }

    #endregion

    #region Content

    // Name and per-language text, and picking the text to render.

    /// <summary>
    /// Replaces the name and every translation.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="translations">Text per language</param>
    public void Update(
        string name,
        IEnumerable<NotificationTemplateTranslation> translations)
    {
        List<NotificationTemplateTranslation> list = [.. translations];

        if (list.Count == 0)
            throw ExceptionFactory.EmptyCollection("A template needs at least one translation.");

        var languageCount = list
            .Select(x => x.LanguageCode)
            .Distinct()
            .Count();
        if (languageCount != list.Count)
            throw ExceptionFactory.Duplicate("A language can be listed once.");

        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Translations = list;
    }

    /// <summary>
    /// Picks the text of a language, then of the fallback language, then any.
    /// </summary>
    /// <param name="language">Wanted language</param>
    /// <param name="fallbackLanguage">Fallback language</param>
    /// <returns>The translation</returns>
    public NotificationTemplateTranslation Translate(
        string? language,
        string fallbackLanguage)
        => Find(language)
            ?? Find(fallbackLanguage)
            ?? Translations[0];

    /// <summary>
    /// Finds the text of a language.
    /// </summary>
    /// <param name="language">Language</param>
    /// <returns>The translation, or null when absent</returns>
    private NotificationTemplateTranslation? Find(string? language)
        => Translations.FirstOrDefault(x => string.Equals(x.LanguageCode, language, StringComparison.OrdinalIgnoreCase));

    #endregion
}
