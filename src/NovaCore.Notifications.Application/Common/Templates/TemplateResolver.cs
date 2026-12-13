using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.Application.Common.Templates;

/// <summary>
/// Picks between a tenant's template and the built-in text.
/// </summary>
public sealed class TemplateResolver(INotificationTemplateReadService templateReadService) : ITemplateResolver
{
    /// <summary>Language used when the wanted one has no text.</summary>
    public const string FallbackLanguage = "en";

    public async Task<TemplateText?> RenderAsync(
        TemplateQuery query,
        IReadOnlyDictionary<string, string> variables,
        CancellationToken ct = default)
    {
        var template = await templateReadService.FindForRenderAsync(
            query.Code,
            query.Channel,
            query.AppId,
            ct);

        var translation = template?.Translate(query.Language, FallbackLanguage);
        var text = translation is null
            ? BuiltIn(query)
            : new TemplateText(translation.Subject, translation.Body);

        return text is null
            ? null
            : TemplateRenderer.Render(
                text,
                query.Channel,
                variables);
    }

    private static TemplateText? BuiltIn(TemplateQuery query)
    {
        var text = SystemTemplates
            .Find(query.Code, query.Channel)
            ?.TextFor(query.Language, FallbackLanguage);
        return text is null
            ? null
            : new TemplateText(text.Subject, text.Body);
    }
}
