using System.Net.Http.Json;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Sends through the Telegram bot of the tenant
/// </summary>
/// <remarks>
/// The bot token is part of the URL, so neither requests nor errors may be logged with it.
/// </remarks>
public sealed class TelegramChannelSender(
    IHttpClientFactory httpClientFactory) : IChannelSender
{
    /// <summary>Name of the HTTP client</summary>
    public const string ClientName = "telegram";

    public ChannelType Channel => ChannelType.Telegram;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var token = settings.GetValueOrDefault("botToken");
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("The Telegram channel has no botToken setting.");

        var body = new
        {
            chat_id = dispatch.Recipient,
            text = $"{dispatch.Subject}\n\n{dispatch.Body}",
        };
        var client = httpClientFactory.CreateClient(ClientName);
        using var response = await client.PostAsJsonAsync(
            $"https://api.telegram.org/bot{token}/sendMessage",
            body,
            ct);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Telegram refused the message with status {(int)response.StatusCode}.");
    }
}
