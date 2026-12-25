using System.Text.Json.Serialization;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Models;

public sealed record TelegramSendRequest(
    [property: JsonPropertyName("chat_id")] string ChatId,
    [property: JsonPropertyName("text")] string Text);
