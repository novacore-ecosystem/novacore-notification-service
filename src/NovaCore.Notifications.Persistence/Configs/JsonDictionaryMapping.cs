using System.Text.Json;

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace NovaCore.Notifications.Persistence.Configs;

internal static class JsonDictionaryMapping
{
    /// <summary>
    /// Stores a string dictionary as one jsonb column.
    /// </summary>
    /// <param name="builder">Property builder</param>
    /// <returns>The same builder</returns>
    internal static PropertyBuilder<Dictionary<string, string>> HasJsonbConversion(
        this PropertyBuilder<Dictionary<string, string>> builder)
    {
        var comparer = new ValueComparer<Dictionary<string, string>>(
            (left, right) => Serialize(left!) == Serialize(right!),
            value => Serialize(value).GetHashCode(),
            value => Deserialize(Serialize(value)));

        builder
            .HasColumnType("jsonb")
            .HasConversion(
                value => Serialize(value),
                text => Deserialize(text),
                comparer);

        return builder;
    }

    /// <summary>
    /// Writes a dictionary as json.
    /// </summary>
    /// <param name="value">Dictionary</param>
    /// <returns>The json</returns>
    private static string Serialize(Dictionary<string, string> value)
        => JsonSerializer.Serialize(value);

    /// <summary>
    /// Reads a dictionary from json.
    /// </summary>
    /// <param name="text">Json</param>
    /// <returns>The dictionary</returns>
    private static Dictionary<string, string> Deserialize(string text)
        => JsonSerializer.Deserialize<Dictionary<string, string>>(text) ?? [];
}
