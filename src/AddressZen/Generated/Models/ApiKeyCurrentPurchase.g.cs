// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>API Key Batch Purchase</summary>
public sealed class ApiKeyCurrentPurchase
{
    /// <summary><c>string</c> or <c>null</c> The date when this purchase will expire in simplified extended ISO format (ISO 8601). This is typically 365 days from the time of first use. This field will be <c>null</c> if the purchase has not yet been used.</summary>
    [JsonPropertyName("expires")]
    public string? Expires { get; set; }

    /// <summary>Number of procured lookups from this purchase.</summary>
    [JsonPropertyName("purchased")]
    public int Purchased { get; set; }

    /// <summary>Number of consumed lookups off this purchase.</summary>
    [JsonPropertyName("consumed")]
    public int Consumed { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
