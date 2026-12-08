using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen.Json;

/// <summary>Reads any JSON value into a <see cref="Scalar"/> and writes it back as it was.</summary>
internal sealed class ScalarConverter : JsonConverter<Scalar>
{
    public override Scalar Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return new Scalar(document.RootElement);
    }

    public override void Write(Utf8JsonWriter writer, Scalar value, JsonSerializerOptions options)
    {
        if (value.Kind == JsonValueKind.Undefined)
        {
            writer.WriteNullValue();
            return;
        }

        value.Value.WriteTo(writer);
    }
}
