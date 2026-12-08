// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Licensee</summary>
public sealed class Licensee
{
    /// <summary>An immutable ID provided for every licensee. Primarily used for paginated list requests.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Uniquely identifies a licensee for a key.</summary>
    [JsonPropertyName("key")]
    public string Key { get; set; } = null!;

    /// <summary>Timestamp for when the licensee was created</summary>
    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = null!;

    /// <summary>Licensee individual or organisation name</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>Licensee's first, second and third line address as well as post town concatenated by commas</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>Licensee's postcode</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>A list of allowed URLs. An empty list disables the check.</summary>
    [JsonPropertyName("whitelist")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Whitelist { get; set; } = [];

    [JsonPropertyName("daily")]
    [JsonConverter(typeof(Json.LenientObjectConverter<LicenseeDailyUsage>))]
    public LicenseeDailyUsage Daily { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
