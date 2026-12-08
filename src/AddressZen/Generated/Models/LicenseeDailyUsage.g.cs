// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>LicenseeDaily</summary>
public sealed class LicenseeDailyUsage
{
    /// <summary>The maximum number of lookups this licensee can perform in a day. <c>null</c> indicates the limit is not active</summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>The number of lookups performed by the licensee on the day represented by <c>licensees.daily.updatedAt</c></summary>
    [JsonPropertyName("count")]
    public int Count { get; set; }

    /// <summary>The timestamp when the limit was last used.</summary>
    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
