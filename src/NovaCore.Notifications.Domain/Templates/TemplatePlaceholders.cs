using System.Text.RegularExpressions;

namespace NovaCore.Notifications.Domain.Templates;

/// <summary>
/// Syntax of the replaceable keys of a template, written as <c>{{key}}</c>.
/// </summary>
public static partial class TemplatePlaceholders
{
    /// <summary>
    /// Matches one placeholder; the first group is its key.
    /// </summary>
    /// <returns>The pattern</returns>
    [GeneratedRegex(@"\{\{\s*(\w+)\s*\}\}")]
    public static partial Regex Pattern();

    /// <summary>
    /// Lists the keys a text uses.
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>Every key once</returns>
    public static IReadOnlyList<string> KeysOf(string text)
    {
        var keys = Pattern()
            .Matches(text)
            .Select(x => x.Groups[1].Value)
            .Distinct()
            .ToList();
        return keys;
    }
}
