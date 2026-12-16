using System.Text.Json;
using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.Infrastructure.Messaging.Processing;

internal static class EventVariables
{
    /// <summary>
    /// Flattens the simple values of an event for templates and rules, leaving secrets out
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>Values by camel case name</returns>
    internal static Dictionary<string, string> From(string message)
    {
        using var document = JsonDocument.Parse(message);

        var properties = document.RootElement
            .EnumerateObject()
            .Where(x => IsSimple(x.Value) && !RuleEvents.IsSecret(x.Name));

        Dictionary<string, string> variables = new(
            StringComparer.OrdinalIgnoreCase);
        foreach (var property in properties)
        {
            var name = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
            variables[name] = property.Value.ToString();
        }

        return variables;
    }

    /// <summary>
    /// Whether a value can be placed into a text
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for text, numbers and booleans</returns>
    private static bool IsSimple(JsonElement value)
        => value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False;
}
