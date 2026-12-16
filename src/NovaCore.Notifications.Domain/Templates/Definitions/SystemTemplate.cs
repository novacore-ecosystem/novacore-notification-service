using NovaCore.Notifications.Domain.Templates.RegexPatterns;

namespace NovaCore.Notifications.Domain.Templates.Definitions;

/// <summary>
/// Message the system itself sends: its event, the keys it fills and the built in wording
/// </summary>
public sealed record SystemTemplate(
    string Code,
    ChannelType Channel,
    string EventType,
    string Description,
    IReadOnlyList<TemplateVariable> Variables,
    IReadOnlyList<SystemTemplateText> Texts)
{
    /// <summary>
    /// Picks the built in wording of a language, or of the fallback one
    /// </summary>
    /// <param name="language">Wanted language</param>
    /// <param name="fallbackLanguage">Fallback language</param>
    /// <returns>The wording</returns>
    public SystemTemplateText TextFor(
        string? language,
        string fallbackLanguage)
        => Find(language)
            ?? Find(fallbackLanguage)
            ?? Texts[0];

    /// <summary>
    /// Creates the translations a new template starts with
    /// </summary>
    /// <returns>One translation per language</returns>
    public IReadOnlyList<NotificationTemplateTranslation> Translations()
    {
        var translations = Texts
            .Select(x => NotificationTemplateTranslation.Create(
                x.LanguageCode,
                x.Subject,
                x.Body))
            .ToList();
        return translations;
    }

    /// <summary>
    /// Whether stored wording still carries everything the message is useless without
    /// </summary>
    /// <param name="translation">Stored text</param>
    /// <returns>True when it can be sent</returns>
    public bool CanSend(NotificationTemplateTranslation translation)
    {
        if (string.IsNullOrWhiteSpace(translation.Subject) || string.IsNullOrWhiteSpace(translation.Body))
            return false;

        var used = KeysOf($"{translation.Subject}\n{translation.Body}");
        return MissingRequired(used).Count == 0;
    }

    /// <summary>
    /// Refuses wording that uses a key the event does not supply, or leaves out a required one
    /// </summary>
    /// <param name="translations">Text per language</param>
    public void EnsureSupports(
        IEnumerable<NotificationTemplateTranslation> translations)
    {
        foreach (var translation in translations)
        {
            var used = KeysOf($"{translation.Subject}\n{translation.Body}");
            EnsureKnown(used);
            EnsureRequired(used, translation.LanguageCode);
        }
    }

    private void EnsureKnown(IReadOnlyList<string> used)
    {
        var known = Variables
            .Select(x => x.Key)
            .ToList();
        var unknown = used
            .Except(known)
            .ToList();
        if (unknown.Count > 0)
            throw ExceptionFactory.InvalidFormat(
                $"Template \"{Code}\" cannot fill: {string.Join(", ", unknown)}. Available keys: {string.Join(", ", known)}.");
    }

    private void EnsureRequired(
        IReadOnlyList<string> used,
        string language)
    {
        var missing = MissingRequired(used);
        if (missing.Count > 0)
            throw ExceptionFactory.RequiredField(
                $"Template \"{Code}\" must use {string.Join(", ", missing)} in language \"{language}\".");
    }

    private List<string> MissingRequired(IReadOnlyList<string> used)
    {
        var missing = Variables
            .Where(x => x.IsRequired)
            .Select(x => x.Key)
            .Except(used)
            .ToList();
        return missing;
    }

    private static List<string> KeysOf(string text)
    {
        var keys = TemplatePatterns
            .Placeholder()
            .Matches(text)
            .Select(x => x.Groups[1].Value)
            .Distinct()
            .ToList();
        return keys;
    }

    private SystemTemplateText? Find(string? language)
        => Texts.FirstOrDefault(x => string.Equals(
            x.LanguageCode,
            language,
            StringComparison.OrdinalIgnoreCase));
}
