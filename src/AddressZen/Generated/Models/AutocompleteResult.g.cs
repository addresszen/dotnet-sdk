// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>AutocompleteResponseResult</summary>
public sealed class AutocompleteResult
{
    [JsonPropertyName("hits")]
    [JsonConverter(typeof(Json.LenientListConverter<AddressSuggestion>))]
    public IReadOnlyList<AddressSuggestion> Hits { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
