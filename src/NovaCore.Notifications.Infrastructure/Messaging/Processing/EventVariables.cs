using System.Text.Json;

namespace NovaCore.Notifications.Infrastructure.Messaging.Processing;

internal static class EventVariables
{
    private static readonly string[] _secretMarkers = ["password", "token", "secret", "code", "link"];

    /// <summary>
    /// Flattens the simple values of an event for templates and rules, leaving secrets out.
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>Values by camel case name</returns>
    internal static Dictionary<string, string> From(string message)
    {
        using var document = JsonDocument.Parse(message);

        var properties = document.RootElement
            .EnumerateObject()
            .Where(x => IsSimple(x.Value) && !IsSecret(x.Name));

        Dictionary<string, string> variables = new(StringComparer.OrdinalIgnoreCase);
        foreach (var property in properties)
        {
            var name = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
            variables[name] = property.Value.ToString();
        }

        return variables;
    }

    /// <summary>
    /// Whether a value can be placed into a text.
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for text, numbers and booleans</returns>
    private static bool IsSimple(JsonElement value)
        => value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False;

    /// <summary>
    /// Whether a property may carry a secret.
    /// </summary>
    /// <param name="name">Property name</param>
    /// <returns>True when it may</returns>
    private static bool IsSecret(string name)
        => _secretMarkers.Any(x => name.Contains(x, StringComparison.OrdinalIgnoreCase));
}
