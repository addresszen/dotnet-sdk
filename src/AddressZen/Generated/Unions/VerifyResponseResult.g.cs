// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using AddressZen.Json;

namespace AddressZen;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>UsaVerifyMatch</c>, <c>UsaVerifyNoMatch</c>.
/// </remarks>
[JsonConverter(typeof(VerifyResponseResultConverter))]
public interface IVerifyResponseResult
{
    /// <summary>Submitted query</summary>
    string Query { get; }

    /// <summary>Submitted city</summary>
    string QueryCity { get; }

    /// <summary>Submitted state</summary>
    string QueryState { get; }

    /// <summary>Submitted zip_code</summary>
    string QueryZipCode { get; }

    /// <summary>The number of addresses we matched to the input. We return the closest match by default.</summary>
    long Count { get; }

    /// <summary>A score between 0 and 1.</summary>
    double Fit { get; }

    /// <summary>A score between 0 and 1.</summary>
    double Confidence { get; }

    /// <summary>Additional information about the match.</summary>
    string MatchInformation { get; }

    /// <summary>Primary delivery address</summary>
    string AddressLineOne { get; }

    /// <summary>Secondary address information</summary>
    string AddressLineTwo { get; }

    /// <summary>City name</summary>
    string City { get; }

    /// <summary>State name</summary>
    string State { get; }

    /// <summary>ZIP+4 code (ZIP-ZIP4) when the address matches to a ZIP+4, such as <c>88310-5631</c>, otherwise the 5-digit ZIP code. Outside the United States, the postal code</summary>
    string ZipCode { get; }

    /// <summary>2-letter ISO country code</summary>
    string CountryIso2 { get; }
}

internal sealed class VerifyResponseResultConverter : JsonConverter<IVerifyResponseResult>
{
    public override IVerifyResponseResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Matches(value, "match", (object?)null))
        {
            return Union.Read(value, JsonContext.Default.UsaVerifyNoMatch);
        }

        return Union.Read(value, JsonContext.Default.UsaVerifyMatch);
    }

    public override void Write(Utf8JsonWriter writer, IVerifyResponseResult value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case UsaVerifyMatch variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.UsaVerifyMatch);
                break;
            case UsaVerifyNoMatch variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.UsaVerifyNoMatch);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a VerifyResponseResult variant.");
        }
    }
}
