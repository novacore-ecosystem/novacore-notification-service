using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Apis;
using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Models;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram;

/// <summary>
/// Sends through the Telegram bot of the tenant
/// </summary>
/// <remarks>
/// The bot token is part of the URL, so errors are built without the request address
/// </remarks>
public sealed class TelegramService(ITelegramBotApi api) : ITelegramService
{
    public ChannelType Channel => ChannelType.Telegram;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var token = settings.GetValueOrDefault(TelegramConstants.BotTokenSetting);
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("The Telegram channel has no botToken setting.");

        var request = new TelegramSendRequest(
            dispatch.Recipient,
            $"{dispatch.Subject}\n\n{dispatch.Body}");

        using var response = await api.SendMessageAsync(token, request, ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Telegram refused the message with status {(int)response.StatusCode}.");
    }
}
