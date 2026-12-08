// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Address Suggestion</summary>
/// <remarks>
/// Represents an address suggestion for any address in the world
/// </remarks>
public sealed class AddressSuggestion
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Address Suggestion to be displayed to the user</summary>
    [JsonPropertyName("suggestion")]
    public string Suggestion { get; set; } = null!;

    /// <summary>Always an empty object (<c>{}</c>). Retrieve the full address with <c>id</c></summary>
    [JsonPropertyName("urls")]
    [JsonConverter(typeof(Json.LenientObjectConverter<IReadOnlyDictionary<string, JsonElement>>))]
    public IReadOnlyDictionary<string, JsonElement> Urls { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
