using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

internal static class DispatchJournalSetup
{
    private const string _collectionName = "notification_dispatches";
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers the Mongo journal.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddDispatchJournal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["Mongo:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Mongo:ConnectionString is not configured.");
        var databaseName = configuration["Mongo:Database"] ?? _defaultDatabase;

        DispatchMapping.Register();
        services.AddSingleton(_ => new MongoClient(connectionString)
            .GetDatabase(databaseName)
            .GetCollection<NotificationDispatch>(_collectionName));
        services.AddSingleton<IDispatchStore, MongoDispatchStore>();
        services.AddHostedService<DispatchIndexInitializer>();

        return services;
    }
}
