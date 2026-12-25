using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Apis;
using NovaCore.Notifications.Infrastructure.ExternalApis.Telegram.Interceptors;

using Refit;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Telegram;

public static class TelegramExtensions
{
    /// <summary>
    /// Registers the Telegram API, its raw-log handler and the sender
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddTelegram(this IServiceCollection services)
    {
        services.AddTransient<TelegramRawLogHandler>();
        services
            .AddRefitClient<ITelegramBotApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri(TelegramConstants.ApiUrl))
            .AddHttpMessageHandler<TelegramRawLogHandler>();

        services.AddScoped<TelegramService>();
        services.AddScoped<ITelegramService>(provider => provider.GetRequiredService<TelegramService>());
        services.AddScoped<IChannelSender>(provider => provider.GetRequiredService<TelegramService>());

        return services;
    }
}
