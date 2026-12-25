using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Models;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Sends through the Zalo Official Account of the tenant
/// </summary>
/// <remarks>
/// Zalo answers 200 even when it refuses a message; the refusal is in the error field of the body
/// </remarks>
public sealed class ZaloService(IZaloOaApiV3 api) : IZaloService
{
    public ChannelType Channel => ChannelType.Zalo;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        var token = settings.GetValueOrDefault(ZaloConstants.AccessTokenSetting);
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("The Zalo channel has no accessToken setting.");

        var text = string.IsNullOrWhiteSpace(dispatch.Subject)
            ? dispatch.Body
            : $"{dispatch.Subject}\n\n{dispatch.Body}";
        var request = new ZaloSendRequest(
            new ZaloRecipient(dispatch.Recipient),
            new ZaloMessage(text));

        using var response = await api.SendCustomerServiceAsync(token, request, ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Zalo refused the message with status {(int)response.StatusCode}.");

        var errorCode = response.Content?.Error ?? 0;
        if (errorCode != 0)
            throw new InvalidOperationException($"Zalo refused the message with error {errorCode}.");
    }
}
