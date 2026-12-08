// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>PlaceResponseResult</summary>
public sealed class PlaceResult
{
    /// <summary>List of up to 10 matching places</summary>
    [JsonPropertyName("hits")]
    [JsonConverter(typeof(Json.LenientListConverter<PlaceSuggestion>))]
    public IReadOnlyList<PlaceSuggestion> Hits { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
