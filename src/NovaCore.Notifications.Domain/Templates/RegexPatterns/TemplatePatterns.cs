using System.Text.RegularExpressions;

namespace NovaCore.Notifications.Domain.Templates.RegexPatterns;

public static partial class TemplatePatterns
{
    [GeneratedRegex(@"\{\{\s*(\w+)\s*\}\}", RegexOptions.Compiled, matchTimeoutMilliseconds: 500)]
    public static partial Regex Placeholder();
}
