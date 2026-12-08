// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Carrier Object</summary>
public sealed class Carrier
{
    /// <summary>The [Mobile Country Code](https://en.wikipedia.org/wiki/Mobile_country_code) for the carrier.</summary>
    [JsonPropertyName("network_code")]
    public string? NetworkCode { get; set; }

    /// <summary>The full name of the carrier that number is associated with.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>Country that number is associated with. In ISO 3166-1 alpha-2 format.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>Type of network that number is associated with. Known values: <c>mobile</c>, <c>landline</c>, <c>landline_premium</c>, <c>landline_tollfree</c>, <c>virtual</c>, <c>unknown</c>, <c>pager</c>, <c>mobile_or_landline</c>, <c>shared_cost</c>, <c>uan</c>, <c>voicemail</c>. Others may appear.</summary>
    [JsonPropertyName("network_type")]
    public string? NetworkType { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
