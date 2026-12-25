using System.Text.Json.Serialization;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Models;

public sealed record ZaloSendRequest(
    [property: JsonPropertyName("recipient")] ZaloRecipient Recipient,
    [property: JsonPropertyName("message")] ZaloMessage Message);

public sealed record ZaloRecipient(
    [property: JsonPropertyName("user_id")] string UserId);

public sealed record ZaloMessage(
    [property: JsonPropertyName("text")] string Text);
