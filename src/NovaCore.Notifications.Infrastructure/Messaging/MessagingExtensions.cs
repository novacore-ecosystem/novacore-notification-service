using MongoDB.Driver;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Inbox;
using NovaCore.BuildingBlock.Messaging.Inbox.Configuration;
using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;

namespace NovaCore.Notifications.Infrastructure.Messaging;

internal static class MessagingExtensions
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers the event consumers and the inbox that retries them.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var kafka = configuration.GetSection("Kafka").Get<KafkaOptions>() ?? new();
        var mongoConnectionString = configuration["Mongo:ConnectionString"]
            ?? throw new InvalidOperationException("Mongo:ConnectionString is not configured.");
        var mongoDatabase = configuration["Mongo:Database"] ?? _defaultDatabase;

        services.Configure<MessagingSourceSettings>(configuration.GetSection(MessagingSourceSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, AccountEventConsumer>();
        services.AddSingleton<IIntegrationEventConsumer, OrderEventConsumer>();
        services.AddSingleton<IIntegrationEventConsumer, TenancyEventConsumer>();

        services.AddKafkaMessaging(ServiceNames.Self, kafka);
        services.AddMongoInbox(new MongoInboxOptions
        {
            Database = new MongoClient(mongoConnectionString).GetDatabase(mongoDatabase),
        });
        services.AddInbox(ToInboxOptions(configuration));

        return services;
    }

    /// <summary>
    /// Builds inbox options whose retries double from two seconds up to five minutes.
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>Options, overridden by the Inbox section</returns>
    private static InboxOptions ToInboxOptions(IConfiguration configuration)
    {
        var options = new InboxOptions
        {
            PollingInterval = TimeSpan.FromSeconds(2),
            MaxRetryCount = 8,
            InitialRetryDelay = TimeSpan.FromSeconds(2),
            MaximumRetryDelay = TimeSpan.FromMinutes(5),
        };
        configuration.GetSection("Inbox").Bind(options);

        return options;
    }
}
