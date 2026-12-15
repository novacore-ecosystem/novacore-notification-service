using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Persistence.Contexts.Dispatches;

internal static class DispatchJournalSetup
{
    private const string _collectionName = "notification_dispatches";
    private const string _holdCollectionName = "notification_dispatch_holds";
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
        var connectionString = configuration.GetConnectionString("MongoDB");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");
        var databaseName = configuration["Mongo:Database"] ?? _defaultDatabase;

        DispatchMapping.Register();
        var database = new MongoClient(connectionString).GetDatabase(databaseName);
        services.AddSingleton(_ => database.GetCollection<NotificationDispatch>(_collectionName));
        services.AddSingleton(_ => database.GetCollection<DispatchHold>(_holdCollectionName));
        services.AddSingleton<IDispatchStore, MongoDispatchStore>();
        services.AddSingleton<IDispatchHoldStore, MongoDispatchHoldStore>();
        services.AddHostedService<DispatchIndexInitializer>();

        return services;
    }
}
