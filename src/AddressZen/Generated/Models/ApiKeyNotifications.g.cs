// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>API Key Notifications</summary>
public sealed class ApiKeyNotifications
{
    /// <summary>A list of email addresses designated by you to receive notifications about this key.</summary>
    [JsonPropertyName("emails")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Emails { get; set; } = [];

    /// <summary>Indicates whether email notifications are enabled.</summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    /// <summary>Balance threshold that triggers a reminder email. null means disabled.</summary>
    [JsonPropertyName("balance_threshold")]
    public int? BalanceThreshold { get; set; }

    /// <summary>Send notice when balance hits zero.</summary>
    [JsonPropertyName("no_balance")]
    public bool NoBalance { get; set; }

    /// <summary>Send notice when rate limit is reached.</summary>
    [JsonPropertyName("limit_reached")]
    public bool LimitReached { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
