// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using AddressZen.Json;

namespace AddressZen;

/// <summary>One of 1 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>GeonamesPlace</c>, or UnknownPlaceNative for a variant this SDK version does not know.
/// </remarks>
[JsonConverter(typeof(PlaceNativeConverter))]
public interface IPlaceNative
{
}

/// <summary>A PlaceNative variant this SDK version does not know, kept as sent.</summary>
public sealed class UnknownPlaceNative : IPlaceNative
{
    internal UnknownPlaceNative(JsonElement value) => Value = value;

    /// <summary>The value as the API sent it.</summary>
    public JsonElement Value { get; }
}

internal sealed class PlaceNativeConverter : JsonConverter<IPlaceNative>
{
    public override IPlaceNative Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Matches(value, "dataset", "geonames")
            && Union.Has(value, "id", "dataset", "geonameid", "name", "asciiname", "alternatenames", "language", "latitude", "longitude", "feature_class", "feature_code", "country_code", "country_iso", "cc2", "admin1_name", "admin1_geonameid", "admin1_code", "admin2_name", "admin2_geonameid", "admin2_code", "admin3_code", "admin4_code", "population", "elevation", "dem", "timezone", "modification_date"))
        {
            return Union.Read(value, JsonContext.Default.GeonamesPlace);
        }

        return new UnknownPlaceNative(value.Clone());
    }

    public override void Write(Utf8JsonWriter writer, IPlaceNative value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case GeonamesPlace variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.GeonamesPlace);
                break;
            case UnknownPlaceNative variant:
                variant.Value.WriteTo(writer);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a PlaceNative variant.");
        }
    }
}
