// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>AvailableContext</summary>
public sealed class AvailableContext
{
    /// <summary>3-letter ISO code</summary>
    [JsonPropertyName("iso_3")]
    public string Iso3 { get; set; } = null!;

    /// <summary>2-letter ISO code</summary>
    [JsonPropertyName("iso_2")]
    public string Iso2 { get; set; } = null!;

    /// <summary>Country descriptor to show in an address autocomplete widget</summary>
    [JsonPropertyName("description")]
    public string Description { get; set; } = null!;

    /// <summary>Emoji text icon</summary>
    [JsonPropertyName("emoji")]
    public string Emoji { get; set; } = null!;

    /// <summary>Indicates availability of reverse geolocation search</summary>
    [JsonPropertyName("rgeo")]
    public bool Rgeo { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
