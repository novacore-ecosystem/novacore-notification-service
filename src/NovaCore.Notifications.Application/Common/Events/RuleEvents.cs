using System.Text.Json;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Contract.Orders.Events;
using NovaCore.BuildingBlock.Contract.Users.Events;

namespace NovaCore.Notifications.Application.Common.Events;

/// <summary>
/// Events a rule can react to, and the values each one offers to a template
/// </summary>
public static class RuleEvents
{
    private static readonly string[] _secretMarkers =
    [
        "password",
        "token",
        "secret",
        "code",
        "link",
    ];

    /// <summary>Every event rules are applied to</summary>
    public static IReadOnlyList<RuleEvent> All { get; } =
    [
        Describe(typeof(UserRegisteredIntegrationEvent)),
        Describe(typeof(UserProfileCreatedIntegrationEvent)),
        Describe(typeof(OrderCreatedIntegrationEvent)),
        Describe(typeof(OrderConfirmedIntegrationEvent)),
        Describe(typeof(OrderCancelledIntegrationEvent)),
    ];

    /// <summary>
    /// Whether rules are applied to the event
    /// </summary>
    /// <param name="eventType">Event type</param>
    /// <returns>True when a rule for it can fire</returns>
    public static bool Contains(string eventType)
        => All.Any(x => x.EventType == eventType);

    /// <summary>
    /// Whether a value must never reach a template
    /// </summary>
    /// <param name="name">Property name</param>
    /// <returns>True for a secret</returns>
    public static bool IsSecret(string name)
        => _secretMarkers.Any(x => name.Contains(
            x,
            StringComparison.OrdinalIgnoreCase));

    private static RuleEvent Describe(Type contract)
    {
        var variables = contract
            .GetProperties()
            .Where(x => IsSimple(x.PropertyType) && !IsSecret(x.Name))
            .Select(x => JsonNamingPolicy.CamelCase.ConvertName(x.Name))
            .ToArray();

        return new RuleEvent(contract.Name, variables);
    }

    private static bool IsSimple(Type type)
    {
        var actual = Nullable.GetUnderlyingType(type) ?? type;
        return actual.IsPrimitive
            || actual == typeof(string)
            || actual == typeof(decimal)
            || actual == typeof(Guid)
            || actual == typeof(DateTime)
            || actual == typeof(DateTimeOffset);
    }
}
