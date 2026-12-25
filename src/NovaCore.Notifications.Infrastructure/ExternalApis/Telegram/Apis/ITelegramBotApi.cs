using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Models;

using Refit;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Apis;

/// <summary>
/// Bot API of Telegram
/// </summary>
/// <remarks>
/// The bot token is part of the path
/// </remarks>
public interface ITelegramBotApi
{
    [Post("/bot{token}/sendMessage")]
    Task<IApiResponse> SendMessageAsync(
        string token,
        [Body] TelegramSendRequest request,
        CancellationToken ct = default);
}
