using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AddressZen.Json;

/// <summary>The checks generated union converters pick a variant with.</summary>
internal static class Union
{
    /// <summary>True when <paramref name="value"/> has field <paramref name="name"/> holding one of <paramref name="allowed"/>.</summary>
    public static bool Matches(JsonElement value, string name, params object?[] allowed) =>
        value.ValueKind == JsonValueKind.Object
        && value.TryGetProperty(name, out var field)
        && allowed.Any(candidate => Equal(field, candidate));

    /// <summary>True when <paramref name="value"/> is an object with every one of <paramref name="names"/>.</summary>
    public static bool Has(JsonElement value, params string[] names) =>
        value.ValueKind == JsonValueKind.Object && names.All(name => value.TryGetProperty(name, out _));

    public static T Read<T>(JsonElement value, JsonTypeInfo<T> type) =>
        JsonSerializer.Deserialize(value, type) ?? throw new JsonException($"Expected {typeof(T).Name}, got null.");

    private static bool Equal(JsonElement field, object? candidate) => candidate switch
    {
        null => field.ValueKind == JsonValueKind.Null,
        string text => field.ValueKind == JsonValueKind.String && field.GetString() == text,
        bool flag => field.ValueKind == (flag ? JsonValueKind.True : JsonValueKind.False),
        long whole => field.ValueKind == JsonValueKind.Number && field.TryGetInt64(out var n) && n == whole,
        double number => field.ValueKind == JsonValueKind.Number && field.GetDouble() == number,
        _ => false,
    };
}
