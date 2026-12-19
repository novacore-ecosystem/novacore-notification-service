using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Constants;
using NovaCore.Notifications.Domain.Templates.ValueObjects;

namespace NovaCore.Notifications.Application.Common.Templates;

/// <summary>
/// Picks between a tenant's template and the built-in text
/// </summary>
/// <remarks>
/// A system message never depends on stored data: whatever is wrong with it, the built-in text is sent.
/// </remarks>
public sealed class TemplateResolver(
    INotificationTemplateReadService templateReadService,
    IAppLogger<TemplateResolver> logger) : ITemplateResolver
{
    /// <summary>Language used when the wanted one has no text</summary>
    public const string FallbackLanguage = "en";

    public async Task<TemplateText?> RenderAsync(
        TemplateQuery query,
        IReadOnlyDictionary<string, string> variables,
        CancellationToken ct = default)
    {
        var definition = SystemTemplates.Find(query.Code, query.Channel);
        var translation = definition is null
            ? await FindStoredAsync(query, ct)
            : await FindUsableAsync(
                definition,
                query,
                ct);

        var text = translation is null
            ? BuiltIn(definition, query.Language)
            : new TemplateText(translation.Subject, translation.Body);

        return text is null
            ? null
            : TemplateRenderer.Render(
                text,
                query.Channel,
                variables);
    }

    private async Task<NotificationTemplateTranslation?> FindUsableAsync(
        SystemTemplate definition,
        TemplateQuery query,
        CancellationToken ct)
    {
        try
        {
            var translation = await FindStoredAsync(query, ct);
            if (translation is null || definition.CanSend(translation)) return translation;

            logger.Warning(
                "Stored template {Code} is incomplete, the built-in text is sent",
                definition.Code);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.Error(
                error,
                "Stored template {Code} could not be read, the built-in text is sent",
                definition.Code);
        }

        return null;
    }

    private async Task<NotificationTemplateTranslation?> FindStoredAsync(
        TemplateQuery query,
        CancellationToken ct)
    {
        var template = await templateReadService.FindForRenderAsync(
            query.Code,
            query.Channel,
            query.AppId,
            ct);

        return template is { Translations.Count: > 0 }
            ? template.Translate(query.Language, FallbackLanguage)
            : null;
    }

    private static TemplateText? BuiltIn(
        SystemTemplate? definition,
        string? language)
    {
        var text = definition?.TextFor(language, FallbackLanguage);
        return text is null
            ? null
            : new TemplateText(text.Subject, text.Body);
    }
}
