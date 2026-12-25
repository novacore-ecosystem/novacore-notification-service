using Microsoft.Extensions.Logging;

using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Utilities;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Interceptors;

/// <summary>
/// Logs every request and raw answer of the Telegram API
/// </summary>
/// <remarks>
/// The token is masked in the URL; the answer never carries it
/// </remarks>
public sealed class TelegramRawLogHandler(ILogger<TelegramRawLogHandler> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var url = TelegramLogRedactor.RedactUrl(request.RequestUri?.AbsolutePath);
        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(ct);
        logger.LogInformation("Telegram request {Method} {Url}. Body: {Body}",
            request.Method,
            url,
            body);

        var response = await base.SendAsync(request, ct);
        var answer = await response.Content.ReadAsStringAsync(ct);
        logger.LogInformation("Telegram answer to {Url}. Status: {Status}. Body: {Body}",
            url,
            (int)response.StatusCode,
            answer);

        return response;
    }
}
