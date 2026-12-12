namespace NovaCore.Notifications.Application.Common.Templates;

public interface ITemplateResolver
{
    /// <summary>
    /// Renders the text of a code: the stored template, else the built-in one.
    /// </summary>
    /// <param name="query">Which template</param>
    /// <param name="variables">Values by name</param>
    /// <returns>The rendered text, or null when the code is unknown</returns>
    Task<TemplateText?> RenderAsync(
        TemplateQuery query,
        IReadOnlyDictionary<string, string> variables,
        CancellationToken ct = default);
}
