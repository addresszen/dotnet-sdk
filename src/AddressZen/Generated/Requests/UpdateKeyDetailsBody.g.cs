// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON body of <c>UpdateKeyDetails</c>.</summary>
public sealed class UpdateKeyDetailsBody
{
    /// <summary>A name for the key</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; set; }

    [JsonPropertyName("daily_limit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UpdateKeyDetailsDailyLimit? DailyLimit { get; set; }

    [JsonPropertyName("monthly_limit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UpdateKeyDetailsMonthlyLimit? MonthlyLimit { get; set; }

    [JsonPropertyName("individual_limit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UpdateKeyDetailsIndividualLimit? IndividualLimit { get; set; }

    /// <summary>A list of allowed URLs. An empty list disables the check. Up to 10 allowed.</summary>
    [JsonPropertyName("allowed_urls")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? AllowedUrls { get; set; }

    /// <summary>Number of days to preserve personal data stored in your key usage history. Set to 0 to prevent personal data storage</summary>
    [JsonPropertyName("redact_days")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? RedactDays { get; set; }

    [JsonPropertyName("notifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UpdateKeyDetailsNotifications? Notifications { get; set; }

    /// <summary>Accept IP addresses forwarded in the <c>AZ-Source-IP</c> header</summary>
    [JsonPropertyName("ip_forwarding")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IpForwarding { get; set; }

    /// <summary>Datasets you can switch on or off for this key. Datasets set by your plan (<c>paf</c>, <c>mr</c>, <c>nyb</c>, <c>ecad</c>, <c>ecaf</c>) cannot be changed here: sending one with a different value returns a 400.</summary>
    [JsonPropertyName("datasets")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UpdateKeyDetailsDatasets? Datasets { get; set; }
}
