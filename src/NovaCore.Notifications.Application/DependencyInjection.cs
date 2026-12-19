using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Common.Notifications;
using NovaCore.Notifications.Application.Common.Targets;
using NovaCore.Notifications.Application.Common.Templates;

namespace NovaCore.Notifications.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddApplicationBehaviors();
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IDispatchProcessor, DispatchProcessor>();
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
        services.AddScoped<ITemplateResolver, TemplateResolver>();
        services.AddScoped<ISystemTemplateProvisioner, SystemTemplateProvisioner>();
        services.AddScoped<INotificationCenter, NotificationCenter>();
        services.AddScoped<ITargetDelivery, TargetDelivery>();

        return services;
    }
}
