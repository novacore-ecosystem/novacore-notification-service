using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.Notifications.Domain.Mail;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.Notifications.Persistence.Contexts.Dispatches;
using NovaCore.Notifications.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Notifications.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access; the multi-tenancy services must be registered first
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy()
            .AddDispatchJournal(configuration);

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
        => builder.AddNpgsql();

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<NotificationDbContext>(options);

        return services;
    }

    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
        => services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(NotificationDbContext));

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(NotificationDbContext));

        return services;
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
        => services.AddScoped<IUnitOfWork, NotificationUnitOfWork>();

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            builder.Entity<NotificationTemplate>().IsRoot(x => x.Id);
            builder.Entity<NotificationChannel>().IsRoot(x => x.Id);
            builder.Entity<NotificationGroup>().IsRoot(x => x.Id);
            builder.Entity<NotificationRule>().IsRoot(x => x.Id);
            builder.Entity<NotificationCampaign>().IsRoot(x => x.Id);
            builder.Entity<UserNotification>().IsRoot(x => x.Id);
            builder.Entity<Recipient>().IsRoot(x => x.Id);
            builder.Entity<PlatformMailSettings>().IsRoot(x => x.Id);
        });

        return services;
    }
}
