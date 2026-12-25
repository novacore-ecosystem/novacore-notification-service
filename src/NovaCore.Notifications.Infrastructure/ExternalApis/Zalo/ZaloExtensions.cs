using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Interceptors;

using Refit;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo;

public static class ZaloExtensions
{
    /// <summary>
    /// Registers the Zalo API, its raw-log handler and the sender
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddZalo(this IServiceCollection services)
    {
        services.AddTransient<ZaloRawLogHandler>();
        services
            .AddRefitClient<IZaloOaApiV3>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri(ZaloConstants.ApiUrl))
            .AddHttpMessageHandler<ZaloRawLogHandler>();

        services.AddScoped<ZaloService>();
        services.AddScoped<IZaloService>(provider => provider.GetRequiredService<ZaloService>());
        services.AddScoped<IChannelSender>(provider => provider.GetRequiredService<ZaloService>());

        return services;
    }
}
