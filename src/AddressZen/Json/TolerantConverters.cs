using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen.Json;

// Registered on the generated JsonContext. A number arrives where the spec types a string, or a
// numeric string where it types a number: read it rather than fail the response. Any other value
// of the wrong kind (an object where a string is typed) reads as null or the type's default.

/// <summary>Reads a string, or a number or boolean as its JSON text.</summary>
internal sealed class TolerantStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => Tolerant.RawText(ref reader),
            JsonTokenType.True => "true",
            JsonTokenType.False => "false",
            _ => Tolerant.Skip<string>(ref reader),
        };

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}

// Each type has a converter for the value and one for its nullable form: a wrong value reads as
// the default in the first and null in the second. A fraction in a whole number is a wrong value,
// never rounded into a plausible one.

/// <summary>Reads a whole number from a number (<c>3</c> or <c>3.0</c>) or a numeric string.</summary>
internal sealed class TolerantInt64Converter : JsonConverter<long>
{
    public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadInt64(ref reader) ?? 0;

    public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}

/// <inheritdoc cref="TolerantInt64Converter"/>
internal sealed class TolerantNullableInt64Converter : JsonConverter<long?>
{
    public override bool HandleNull => true;

    public override long? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadInt64(ref reader);

    public override void Write(Utf8JsonWriter writer, long? value, JsonSerializerOptions options) =>
        Tolerant.Write(writer, value, writer.WriteNumberValue);
}

/// <summary>Reads a 32-bit whole number from a number (<c>3</c> or <c>3.0</c>) or a numeric string.</summary>
internal sealed class TolerantInt32Converter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadInt32(ref reader) ?? 0;

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}

/// <inheritdoc cref="TolerantInt32Converter"/>
internal sealed class TolerantNullableInt32Converter : JsonConverter<int?>
{
    public override bool HandleNull => true;

    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadInt32(ref reader);

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options) =>
        Tolerant.Write(writer, value, writer.WriteNumberValue);
}

/// <summary>Reads a number from a number or a numeric string.</summary>
internal sealed class TolerantDoubleConverter : JsonConverter<double>
{
    public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadDouble(ref reader) ?? 0;

    public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}

/// <inheritdoc cref="TolerantDoubleConverter"/>
internal sealed class TolerantNullableDoubleConverter : JsonConverter<double?>
{
    public override bool HandleNull => true;

    public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadDouble(ref reader);

    public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options) =>
        Tolerant.Write(writer, value, writer.WriteNumberValue);
}

/// <summary>Reads a boolean from <c>true</c> or <c>false</c>, as JSON or as a string.</summary>
internal sealed class TolerantBooleanConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadBoolean(ref reader) ?? false;

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) =>
        writer.WriteBooleanValue(value);
}

/// <inheritdoc cref="TolerantBooleanConverter"/>
internal sealed class TolerantNullableBooleanConverter : JsonConverter<bool?>
{
    public override bool HandleNull => true;

    public override bool? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Tolerant.ReadBoolean(ref reader);

    public override void Write(Utf8JsonWriter writer, bool? value, JsonSerializerOptions options) =>
        Tolerant.Write(writer, value, writer.WriteBooleanValue);
}

internal static class Tolerant
{
    public static long? ReadInt64(ref Utf8JsonReader reader)
    {
        var text = NumberText(ref reader);
        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            && number == Math.Floor(number) && number >= long.MinValue && number < long.MaxValue
            ? (long)number
            : null;
    }

    public static int? ReadInt32(ref Utf8JsonReader reader) =>
        ReadInt64(ref reader) is { } value and >= int.MinValue and <= int.MaxValue ? (int)value : null;

    public static double? ReadDouble(ref Utf8JsonReader reader) =>
        double.TryParse(NumberText(ref reader), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;

    public static bool? ReadBoolean(ref Utf8JsonReader reader) =>
        reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.String => bool.TryParse(reader.GetString(), out var value) ? value : null,
            _ => Skip<bool?>(ref reader),
        };

    public static void Write<T>(Utf8JsonWriter writer, T? value, Action<T> write)
        where T : struct
    {
        if (value is { } present)
        {
            write(present);
        }
        else
        {
            writer.WriteNullValue();
        }
    }

    public static string RawText(ref Utf8JsonReader reader)
    {
        var bytes = reader.HasValueSequence ? reader.ValueSequence.ToArray() : reader.ValueSpan.ToArray();
        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>The number as text, or null (the value skipped) when it is neither a number nor a string.</summary>
    public static string? NumberText(ref Utf8JsonReader reader) =>
        reader.TokenType switch
        {
            JsonTokenType.Number => RawText(ref reader),
            JsonTokenType.String => reader.GetString()!.Trim(),
            _ => Skip<string>(ref reader),
        };

    /// <summary>Moves past a value of the wrong kind and returns the type's default.</summary>
    public static T? Skip<T>(ref Utf8JsonReader reader)
    {
        reader.Skip();
        return default;
    }
}
