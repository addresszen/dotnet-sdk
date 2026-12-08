// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Place Suggestion</summary>
/// <remarks>
/// Represents a possible place given an autocomplete query.
/// </remarks>
public sealed class PlaceSuggestion
{
    /// <summary>Unique identifier for place</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Place name</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>Longer form description of the place.</summary>
    [JsonPropertyName("descriptive_name")]
    public string DescriptiveName { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1)</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
