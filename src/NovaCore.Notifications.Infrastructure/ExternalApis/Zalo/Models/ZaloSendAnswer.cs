using System.Text.Json.Serialization;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Models;

/// <summary>
/// Answer of Zalo; a refusal comes with HTTP 200 and a non-zero error
/// </summary>
public sealed record ZaloSendAnswer(
    [property: JsonPropertyName("error")] int Error = 0,
    [property: JsonPropertyName("message")] string? Message = null);
