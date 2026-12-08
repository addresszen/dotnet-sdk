// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Place Resolution Response</summary>
public sealed class ResolvePlaceResponse
{
    /// <summary>Known values: <c>2000</c>. Others may appear.</summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }

    /// <summary>Known values: <c>Success</c>. Others may appear.</summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    /// <summary>A geographical place: an administrative division, capital or seat of administration city drawn from GeoNames. <c>GET /places</c> returns a suggestion for each match and <c>GET /places/{place}</c> resolves a suggestion id to the full place. <c>native</c> holds the underlying GeoNames record.</summary>
    [JsonPropertyName("result")]
    [JsonConverter(typeof(Json.LenientObjectConverter<Place>))]
    public Place Result { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
