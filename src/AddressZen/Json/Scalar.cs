using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>
/// A value the spec allows to be more than one scalar type, such as a string or a number. It keeps
/// the token exactly as the API sent it and writes it back unchanged.
/// </summary>
[JsonConverter(typeof(Json.ScalarConverter))]
public readonly struct Scalar : IEquatable<Scalar>
{
    private readonly JsonElement _value;

    /// <summary>Wraps a JSON value.</summary>
    public Scalar(JsonElement value) => _value = value.ValueKind == JsonValueKind.Undefined ? default : value.Clone();

    /// <summary>JSON <c>null</c>. In a request body it sends <c>null</c>, where leaving the property unset sends nothing.</summary>
    public static Scalar Null { get; } = From(writer => writer.WriteNullValue());

    /// <summary>A JSON number.</summary>
    public static implicit operator Scalar(long value) => From(writer => writer.WriteNumberValue(value));

    /// <summary>A JSON number.</summary>
    public static implicit operator Scalar(double value) => From(writer => writer.WriteNumberValue(value));

    /// <summary>A JSON boolean.</summary>
    public static implicit operator Scalar(bool value) => From(writer => writer.WriteBooleanValue(value));

    /// <summary>A JSON string, or <see cref="Null"/> for null.</summary>
    public static implicit operator Scalar(string? value) =>
        value is null ? Null : From(writer => writer.WriteStringValue(value));

    private static Scalar From(Action<Utf8JsonWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            write(writer);
        }

        using var document = JsonDocument.Parse(stream.ToArray());
        return new Scalar(document.RootElement);
    }

    /// <summary>The JSON token kind: <see cref="JsonValueKind.String"/>, <see cref="JsonValueKind.Number"/>, <see cref="JsonValueKind.True"/>, <see cref="JsonValueKind.False"/> or <see cref="JsonValueKind.Null"/>.</summary>
    public JsonValueKind Kind => _value.ValueKind;

    /// <summary>The value as JSON.</summary>
    public JsonElement Value => _value;

    /// <summary>A string as sent, a number as written in the JSON, a boolean as <c>true</c> or <c>false</c>; otherwise null.</summary>
    public string? AsString() => _value.ValueKind switch
    {
        JsonValueKind.String => _value.GetString(),
        JsonValueKind.Number => _value.GetRawText(),
        JsonValueKind.True => "true",
        JsonValueKind.False => "false",
        _ => null,
    };

    /// <summary>Reads a whole number, from a JSON number or a numeric string.</summary>
    public bool TryGetInt64(out long value)
    {
        value = 0;
        return _value.ValueKind switch
        {
            JsonValueKind.Number => _value.TryGetInt64(out value),
            JsonValueKind.String => long.TryParse(_value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value),
            _ => false,
        };
    }

    /// <summary>Reads a number, from a JSON number or a numeric string.</summary>
    public bool TryGetDouble(out double value)
    {
        value = 0;
        return _value.ValueKind switch
        {
            JsonValueKind.Number => _value.TryGetDouble(out value),
            JsonValueKind.String => double.TryParse(_value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value),
            _ => false,
        };
    }

    /// <summary>Reads a JSON boolean.</summary>
    public bool TryGetBoolean(out bool value)
    {
        value = _value.ValueKind == JsonValueKind.True;
        return _value.ValueKind is JsonValueKind.True or JsonValueKind.False;
    }

    /// <inheritdoc/>
    public bool Equals(Scalar other) =>
        Kind == other.Kind && (Kind is JsonValueKind.Undefined || _value.GetRawText() == other._value.GetRawText());

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Scalar other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Kind is JsonValueKind.Undefined ? 0 : _value.GetRawText().GetHashCode();

    /// <summary>The value as <see cref="AsString"/> gives it, or an empty string.</summary>
    public override string ToString() => AsString() ?? "";

    /// <summary>Compares two values by kind and JSON text.</summary>
    public static bool operator ==(Scalar left, Scalar right) => left.Equals(right);

    /// <summary>Compares two values by kind and JSON text.</summary>
    public static bool operator !=(Scalar left, Scalar right) => !left.Equals(right);
}
