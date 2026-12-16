using System.Text.Json;

using MediatR;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Messaging.Processing;

/// <summary>
/// Listens to events of one service and runs the planned commands as the right tenant
/// </summary>
public abstract class SourceEventConsumer(
    ITenantRunner tenantRunner,
    string source,
    IAppLogger<SourceEventConsumer> logger) : IIntegrationEventConsumer
{
    private const string _eventTypeHeader = "event-type";
    private const string _tenantIdHeader = "tenant-id";

    /// <summary>Events listened to</summary>
    protected abstract IReadOnlyList<string> EventTypes { get; }
    public IEnumerable<string> Topics => EventTypes.Select(x => $"{source}.{x.ToLowerInvariant()}");

    /// <summary>
    /// Turns one message into commands
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan, or null when the event is not handled</returns>
    public abstract EventPlan? Plan(
        string eventType,
        string message);

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var eventType = headers.GetValueOrDefault(_eventTypeHeader);
        var plan = eventType is null
            ? null
            : Plan(eventType, message);
        if (plan is null)
        {
            logger.Warning(
                "Skipped a message of {Source} with event type {EventType}",
                source,
                eventType);
            return;
        }

        var tenantId = Guid.TryParse(
            headers.GetValueOrDefault(_tenantIdHeader),
            out var headerTenantId)
            ? headerTenantId
            : plan.TenantId;

        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) =>
            {
                var sender = services.GetRequiredService<ISender>();
                foreach (var command in plan.Commands)
                    await sender.Send(command, token);
            },
            ct);
    }

    /// <summary>
    /// Reads an event
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The event</returns>
    protected static TEvent Read<TEvent>(string message)
        => JsonSerializer.Deserialize<TEvent>(message)
            ?? throw new InvalidOperationException($"The message is not a {typeof(TEvent).Name}.");
}
