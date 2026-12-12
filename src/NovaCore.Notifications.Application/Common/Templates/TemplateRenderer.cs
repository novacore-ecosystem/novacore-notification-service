using System.Net;
using System.Text.RegularExpressions;

namespace NovaCore.Notifications.Application.Common.Templates;

/// <summary>
/// Fills {{name}} placeholders; an unknown one becomes empty.
/// </summary>
public static partial class TemplateRenderer
{
    /// <summary>
    /// Renders a subject and body with variables, escaping the values of HTML channels.
    /// </summary>
    /// <param name="text">Template text</param>
    /// <param name="channel">Channel</param>
    /// <param name="variables">Values by name</param>
    /// <returns>The rendered text</returns>
    public static TemplateText Render(
        TemplateText text,
        ChannelType channel,
        IReadOnlyDictionary<string, string> variables)
    {
        var isHtml = channel == ChannelType.Email;

        return new TemplateText(
            Fill(
                text.Subject,
                variables,
                false),
            Fill(
                text.Body,
                variables,
                isHtml));
    }

    /// <summary>
    /// Replaces every placeholder of one text.
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="variables">Values by name</param>
    /// <param name="encode">Escape the values for HTML</param>
    /// <returns>The filled text</returns>
    private static string Fill(
        string text,
        IReadOnlyDictionary<string, string> variables,
        bool encode)
        => Placeholder().Replace(text, match =>
        {
            var value = variables.GetValueOrDefault(match.Groups[1].Value) ?? string.Empty;

            return encode
                ? WebUtility.HtmlEncode(value)
                : value;
        });

    /// <summary>
    /// Matches one placeholder.
    /// </summary>
    /// <returns>The expression</returns>
    [GeneratedRegex(@"\{\{\s*(\w+)\s*\}\}")]
    private static partial Regex Placeholder();
}
