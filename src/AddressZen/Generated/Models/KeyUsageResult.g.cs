// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Key Usage</summary>
public sealed class KeyUsageResult
{
    /// <summary>Start date in ISO 8601 format.</summary>
    [JsonPropertyName("start")]
    public string Start { get; set; } = null!;

    /// <summary>End date in ISO 8601 format.</summary>
    [JsonPropertyName("end")]
    public string End { get; set; } = null!;

    /// <summary>Total of paid lookups performed in specified period.</summary>
    [JsonPropertyName("total")]
    public int Total { get; set; }

    /// <summary>An array of objects representing number of paid lookups made on specific days, ordered by date. Each object contains a <c>date</c> attribute, which represents the day and a <c>count</c> attribute, which represents the number of paid lookups made on that day.</summary>
    [JsonPropertyName("dailyCount")]
    [JsonConverter(typeof(Json.LenientListConverter<KeyUsageDay>))]
    public IReadOnlyList<KeyUsageDay> DailyCount { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
