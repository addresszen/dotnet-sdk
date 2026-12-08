// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON <c>notifications</c> object of <c>UpdateKeyDetails</c>.</summary>
public sealed class UpdateKeyDetailsNotifications
{
    /// <summary>A list of email addresses designated by you to receive notifications about this key. Up to 5 allowed.</summary>
    [JsonPropertyName("emails")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Emails { get; set; }

    /// <summary>Indicates whether email notifications are enabled.</summary>
    [JsonPropertyName("enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enabled { get; set; }

    /// <summary>Balance threshold that triggers a reminder email. null to disable. Set <see cref="Scalar.Null"/> to send <c>null</c>.</summary>
    [JsonPropertyName("balance_threshold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Scalar? BalanceThreshold { get; set; }

    /// <summary>Send notice when balance hits zero.</summary>
    [JsonPropertyName("no_balance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NoBalance { get; set; }

    /// <summary>Send notice when rate limit is reached.</summary>
    [JsonPropertyName("limit_reached")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? LimitReached { get; set; }
}
