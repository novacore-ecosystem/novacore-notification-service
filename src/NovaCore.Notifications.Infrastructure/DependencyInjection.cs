using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.BuildingBlock.Infrastructure.Mail.Extensions;
using NovaCore.BuildingBlock.Infrastructure.Mail.Options;
using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Infrastructure.Campaigns;
using NovaCore.Notifications.Infrastructure.Delivery;
using NovaCore.Notifications.Infrastructure.Messaging;
using NovaCore.Notifications.Infrastructure.Realtime;

namespace NovaCore.Notifications.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers delivery, live connections, events and scheduled work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddRealtime()
            .AddDelivery(configuration)
            .AddMessaging(configuration)
            .AddCampaignScheduling(configuration);

        return services;
    }

    /// <summary>
    /// Registers the live connections
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRealtime(
        this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddScoped<IRealtimeNotifier, SignalRRealtimeNotifier>();

        return services;
    }

    /// <summary>
    /// Registers the channels and the retry worker
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDelivery(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<DispatchSettings>()
            .Bind(configuration.GetSection(DispatchSettings.Section))
            .Validate(
                HasValidTiming,
                "Dispatch needs a positive PollingInterval, BatchSize, Lease, BaseDelay, MaxAttempts, MaximumDelay and retentions.")
            .ValidateOnStart();

        services.AddEmailChannel(configuration);
        services
            .AddHttpClient(TelegramChannelSender.ClientName)
            .RemoveAllLoggers();
        services.AddScoped<IChannelSender, TelegramChannelSender>();
        services
            .AddHttpClient(ZaloChannelSender.ClientName)
            .RemoveAllLoggers();
        services.AddScoped<IChannelSender, ZaloChannelSender>();
        services.AddScoped<IChannelSender, SignalRChannelSender>();
        services.AddSingleton<IDispatchExecutor, DispatchExecutor>();
        services.AddHostedService<DispatchRetryWorker>();

        return services;
    }

    /// <summary>
    /// Registers the mail provider, or a stand-in that only logs while mail is off
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    private static void AddEmailChannel(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue("Mail:Enabled", false))
        {
            services.AddScoped<IChannelSender, LoggingEmailChannelSender>();
            return;
        }

        var options = new ResendMailOptions
        {
            ApiKey = configuration["Mail:ApiKey"] ?? string.Empty,
            SenderEmail = configuration["Mail:SenderEmail"] ?? string.Empty,
            SenderName = configuration["Mail:SenderName"] ?? string.Empty,
        };
        services.AddInfrastructureMail(options);
        services.AddScoped<IChannelSender, EmailChannelSender>();
    }

    /// <summary>
    /// Whether every timing setting is usable
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when usable</returns>
    private static bool HasValidTiming(DispatchSettings settings)
        => settings.PollingInterval > TimeSpan.Zero
            && settings.BatchSize > 0
            && settings.Lease > TimeSpan.Zero
            && settings.BaseDelay > TimeSpan.Zero
            && settings.MaxAttempts > 0
            && settings.MaximumDelay > TimeSpan.Zero
            && settings.SentRetention > TimeSpan.Zero
            && settings.DeadRetention > TimeSpan.Zero;
}
