using System.Text.RegularExpressions;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Utilities;

/// <summary>
/// Hides the bot token of a URL before it is logged
/// </summary>
internal static partial class TelegramLogRedactor
{
    public static string RedactUrl(string? url)
        => url is null ? string.Empty : BotToken().Replace(url, "/bot***/");

    [GeneratedRegex("/bot[^/]+/")]
    private static partial Regex BotToken();
}
