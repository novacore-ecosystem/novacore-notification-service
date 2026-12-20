using System.Net.Http.Json;
using System.Text.Json;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Sends through the Zalo Official Account of the tenant
/// </summary>
/// <remarks>
/// The access token travels in a header, so neither requests nor errors may be logged with it.
/// Zalo answers 200 even when it refuses a message; the refusal is in the error field of the body.
/// </remarks>
public sealed class ZaloChannelSender(
    IHttpClientFactory httpClientFactory) : IChannelSender
{
    /// <summary>Name of the HTTP client</summary>
    public const string ClientName = "zalo";

    private const string _endpoint = "https://openapi.zalo.me/v3.0/oa/message/cs";

    public ChannelType Channel => ChannelType.Zalo;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var token = settings.GetValueOrDefault("accessToken");
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("The Zalo channel has no accessToken setting.");

        var text = string.IsNullOrWhiteSpace(dispatch.Subject)
            ? dispatch.Body
            : $"{dispatch.Subject}\n\n{dispatch.Body}";
        var body = new
        {
            recipient = new { user_id = dispatch.Recipient },
            message = new { text },
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = JsonContent.Create(body),
        };
        request.Headers.Add("access_token", token);

        var client = httpClientFactory.CreateClient(ClientName);
        using var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Zalo refused the message with status {(int)response.StatusCode}.");

        var errorCode = await ReadErrorCodeAsync(response, ct);
        if (errorCode != 0)
            throw new InvalidOperationException($"Zalo refused the message with error {errorCode}.");
    }

    private static async Task<int> ReadErrorCodeAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        try
        {
            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(ct),
                cancellationToken: ct);

            return document.RootElement.TryGetProperty("error", out var error)
                && error.TryGetInt32(out var code)
                ? code
                : 0;
        }
        catch (JsonException)
        {
            return 0;
        }
    }
}
