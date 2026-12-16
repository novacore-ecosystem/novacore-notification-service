using System.Text.Json;
using Microsoft.Extensions.Options;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.Notifications.Application.Features.Events.Commands.InitializeTenantApp;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Consumers;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.UnitTests.Infrastructure.Messaging.Consumers;

public sealed class TenancyEventConsumerTests
{
    private readonly TenancyEventConsumer _consumer = new(
        Substitute.For<ITenantRunner>(),
        Options.Create(new MessagingSourceSettings()),
        Substitute.For<IAppLogger<SourceEventConsumer>>());

    [Fact]
    public void Topics_IncludeLinkedApps()
        => _consumer.Topics.ShouldContain("tenancy-service.tenantapplinkedintegrationevent");

    [Fact]
    public void Plan_AppLinked_PreparesItInThatTenant()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        var linked = new TenantAppLinkedIntegrationEvent(
            tenantId,
            appId,
            "shop");

        var plan = _consumer.Plan(
            nameof(TenantAppLinkedIntegrationEvent),
            JsonSerializer.Serialize(linked));

        plan.ShouldNotBeNull().TenantId.ShouldBe(tenantId);
        plan.Commands
            .ShouldHaveSingleItem()
            .ShouldBe(new InitializeTenantAppCommand(appId, "shop"));
    }
}
