using NovaCore.BuildingBlock.Contract.Orders.Events;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;
using NovaCore.Notifications.Application.Features.Events.Commands.NotifyNewOrder;
using NovaCore.Notifications.Application.Features.Events.Commands.NotifyOrderStatus;
using NovaCore.Notifications.Domain.Templates.Catalogs;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Messaging.Consumers;

/// <summary>
/// Tells administrators and customers about orders
/// </summary>
public sealed class OrderEventConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources,
    IAppLogger<SourceEventConsumer> logger)
    : SourceEventConsumer(
        tenantRunner,
        sources.Value.Order,
        logger)
{
    protected override IReadOnlyList<string> EventTypes =>
    [
        nameof(OrderCreatedIntegrationEvent),
        nameof(OrderConfirmedIntegrationEvent),
        nameof(OrderCancelledIntegrationEvent),
    ];

    public override EventPlan? Plan(
        string eventType,
        string message)
        => eventType switch
        {
            nameof(OrderCreatedIntegrationEvent) => PlanCreated(
                eventType,
                message),
            nameof(OrderConfirmedIntegrationEvent) => PlanConfirmed(
                eventType,
                message),
            nameof(OrderCancelledIntegrationEvent) => PlanCancelled(
                eventType,
                message),
            _ => null,
        };

    /// <summary>
    /// Plans the new order push
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanCreated(
        string eventType,
        string message)
    {
        var received = Read<OrderCreatedIntegrationEvent>(message);
        var notify = new NotifyNewOrderCommand(
            received.OrderId,
            received.CustomerId,
            received.TotalAmount);
        var rules = new ApplyRulesCommand(
            eventType,
            EventVariables.From(message),
            received.CorrelationId);

        return new EventPlan(
            received.TenantId,
            notify,
            rules);
    }

    /// <summary>
    /// Plans telling the customer the order is confirmed
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanConfirmed(
        string eventType,
        string message)
    {
        var received = Read<OrderConfirmedIntegrationEvent>(message);
        var notify = new NotifyOrderStatusCommand(
            received.OrderId,
            received.CustomerId,
            "Confirmed",
            SystemTemplates.OrderConfirmed,
            null,
            received.TotalAmount);
        var rules = new ApplyRulesCommand(
            eventType,
            EventVariables.From(message),
            received.CorrelationId);

        return new EventPlan(
            received.TenantId,
            notify,
            rules);
    }

    /// <summary>
    /// Plans telling the customer the order is cancelled
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanCancelled(
        string eventType,
        string message)
    {
        var received = Read<OrderCancelledIntegrationEvent>(message);
        var notify = new NotifyOrderStatusCommand(
            received.OrderId,
            received.CustomerId,
            "Cancelled",
            SystemTemplates.OrderCancelled,
            received.Reason,
            null);
        var rules = new ApplyRulesCommand(
            eventType,
            EventVariables.From(message),
            received.CorrelationId);

        return new EventPlan(
            received.TenantId,
            notify,
            rules);
    }
}
