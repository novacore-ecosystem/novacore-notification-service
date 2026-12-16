using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyTenantVersion;
using NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Messaging.Consumers;

/// <summary>
/// Reacts to tenant changes
/// </summary>
public sealed class TenancyEventConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources,
    IAppLogger<SourceEventConsumer> logger)
    : SourceEventConsumer(
        tenantRunner,
        sources.Value.Tenancy,
        logger)
{
    protected override IReadOnlyList<string> EventTypes =>
    [
        nameof(TenantVersionChangedIntegrationEvent),
        nameof(TenantAppLinkedIntegrationEvent),
    ];

    public override EventPlan? Plan(
        string eventType,
        string message)
        => eventType switch
        {
            nameof(TenantVersionChangedIntegrationEvent) => PlanVersion(message),
            nameof(TenantAppLinkedIntegrationEvent) => PlanAppLinked(message),
            _ => null,
        };

    /// <summary>
    /// Plans telling clients about a new configuration version
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanVersion(string message)
    {
        var received = Read<TenantVersionChangedIntegrationEvent>(message);
        var command = new ApplyTenantVersionCommand(
            received.TenantId,
            received.Version);

        // Runs as the host: the change is about the tenant's configuration, not its data
        return new EventPlan(null, command);
    }

    /// <summary>
    /// Plans preparing the data of a tenant for an app it now uses
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanAppLinked(string message)
    {
        var received = Read<TenantAppLinkedIntegrationEvent>(message);
        var command = new InitializeTenantAppCommand(
            received.AppId,
            received.AppCode);

        return new EventPlan(received.TenantId, command);
    }
}
