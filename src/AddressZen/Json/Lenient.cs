using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace AddressZen.Json;

// Generated classes put these on every property holding an object, a union or a list, so a value
// of the wrong kind there reads as null or empty instead of failing the whole response.

/// <summary>Reads an object, or null when the API sent anything else.</summary>
internal sealed class LenientObjectConverter<T> : JsonConverter<T>
    where T : class
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            reader.Skip();
            return null;
        }

        return JsonSerializer.Deserialize(ref reader, Lenient.Info<T>(options));
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value, Lenient.Info<T>(options));
}

/// <summary>Reads a list, empty when the API sent null or no array, skipping items of the wrong kind.</summary>
internal sealed class LenientListConverter<T> : JsonConverter<IReadOnlyList<T>>
{
    public override bool HandleNull => true;

    public override IReadOnlyList<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            reader.Skip();
            return Array.Empty<T>();
        }

        var info = Lenient.Info<T>(options);
        var items = new List<T>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (!Accepts(info, reader.TokenType))
            {
                reader.Skip();
                continue;
            }

            items.Add(JsonSerializer.Deserialize(ref reader, info)!);
        }

        return items;
    }

    // An object or union takes an object; a string or number takes neither an object nor a list;
    // Scalar takes anything.
    private static bool Accepts(JsonTypeInfo<T> info, JsonTokenType token)
    {
        if (typeof(T) == typeof(Scalar) || typeof(T) == typeof(Scalar?) || typeof(T) == typeof(JsonElement))
        {
            return true;
        }

        if (typeof(T).IsInterface || info.Kind is JsonTypeInfoKind.Object or JsonTypeInfoKind.Dictionary)
        {
            return token is JsonTokenType.StartObject or JsonTokenType.Null;
        }

        return token is not (JsonTokenType.StartObject or JsonTokenType.StartArray);
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<T> value, JsonSerializerOptions options)
    {
        var info = Lenient.Info<T>(options);
        writer.WriteStartArray();
        foreach (var item in value)
        {
            JsonSerializer.Serialize(writer, item, info);
        }

        writer.WriteEndArray();
    }
}

internal static class Lenient
{
    public static JsonTypeInfo<T> Info<T>(JsonSerializerOptions options) =>
        (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));
}
