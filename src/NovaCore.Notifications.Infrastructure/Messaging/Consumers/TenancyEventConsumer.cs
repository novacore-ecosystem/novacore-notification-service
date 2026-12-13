using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyTenantVersion;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Messaging.Consumers;

/// <summary>
/// Reacts to tenant configuration changes.
/// </summary>
public sealed class TenancyEventConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources,
    IAppLogger<SourceEventConsumer> logger)
    : SourceEventConsumer(tenantRunner, sources.Value.Tenancy, logger)
{
    protected override IReadOnlyList<string> EventTypes => [nameof(TenantVersionChangedIntegrationEvent)];

    public override EventPlan? Plan(
        string eventType,
        string message)
    {
        if (eventType != nameof(TenantVersionChangedIntegrationEvent)) return null;

        var received = Read<TenantVersionChangedIntegrationEvent>(message);
        var command = new ApplyTenantVersionCommand(received.TenantId, received.Version);

        // Runs as the host: the change is about the tenant's configuration, not its data
        return new EventPlan(null, command);
    }
}
