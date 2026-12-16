using MongoDB.Driver;

using NovaCore.BuildingBlock.BackgroundJobs;
using NovaCore.BuildingBlock.BackgroundJobs.Configuration;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo.Configuration;

namespace NovaCore.Notifications.Infrastructure.Campaigns;

internal static class CampaignExtensions
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Schedules campaign execution, unless switched off
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddCampaignScheduling(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (!configuration.GetValue("Campaigns:Enabled", true)) return services;

        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");
        var database = new MongoClient(connectionString)
            .GetDatabase(configuration["Mongo:Database"] ?? _defaultDatabase);

        services.AddMongoJobStore(new MongoJobStoreOptions
        {
            Database = database,
        });
        services.AddBackgroundJobs(new BackgroundJobOptions
        {
            WorkerCount = 1,
            MaxAttempts = 3,
        });
        services.AddRecurringJob<CampaignJob>();

        return services;
    }
}
