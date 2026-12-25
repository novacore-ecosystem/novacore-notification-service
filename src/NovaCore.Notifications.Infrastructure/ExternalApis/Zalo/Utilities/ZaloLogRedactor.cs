using System.Text.RegularExpressions;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Utilities;

/// <summary>
/// Hides tokens and secrets in raw traffic before it is logged
/// </summary>
internal static partial class ZaloLogRedactor
{
    private const string _mask = "***";

    public static string Redact(string text)
        => JsonSecret().Replace(text, $"\"$1\":\"{_mask}\"");

    [GeneratedRegex("\"(access_token|refresh_token|secret_key)\"\\s*:\\s*\"[^\"]*\"", RegexOptions.IgnoreCase)]
    private static partial Regex JsonSecret();
}
