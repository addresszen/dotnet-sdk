// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>API Key Monthly Limit</summary>
public sealed class ApiKeyMonthlyLimit
{
    /// <summary><c>number</c> or <c>null</c>. The monthly lookup limit currently set on your key. <c>null</c> means the limit is currently disabled.</summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>Number of lookups performed this month which count towards your monthly limit.</summary>
    [JsonPropertyName("consumed")]
    public int Consumed { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
