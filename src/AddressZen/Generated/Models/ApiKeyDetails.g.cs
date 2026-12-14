// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>API Key Details</summary>
public sealed class ApiKeyDetails
{
    /// <summary>A name for the key</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>A list of available contexts for a key</summary>
    [JsonPropertyName("contexts")]
    [JsonConverter(typeof(Json.LenientListConverter<AvailableContext>))]
    public IReadOnlyList<AvailableContext> Contexts { get; set; } = [];

    [JsonPropertyName("lookups_remaining")]
    public int LookupsRemaining { get; set; }

    /// <summary>API Key Daily Limit</summary>
    [JsonPropertyName("daily_limit")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyDailyLimit>))]
    public ApiKeyDailyLimit DailyLimit { get; set; } = null!;

    /// <summary>API Key Monthly Limit</summary>
    [JsonPropertyName("monthly_limit")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyMonthlyLimit>))]
    public ApiKeyMonthlyLimit MonthlyLimit { get; set; } = null!;

    /// <summary>API Key Individual Limit</summary>
    [JsonPropertyName("individual_limit")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyIndividualLimit>))]
    public ApiKeyIndividualLimit IndividualLimit { get; set; } = null!;

    /// <summary>A list of allowed URLs. An empty list disables the check.</summary>
    [JsonPropertyName("allowed_urls")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> AllowedUrls { get; set; } = [];

    /// <summary>Number of days to preserve personal data stored in your key usage history. Set to 0 to prevent personal data storage</summary>
    [JsonPropertyName("redact_days")]
    public long RedactDays { get; set; }

    /// <summary>API Key Notifications</summary>
    [JsonPropertyName("notifications")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyNotifications>))]
    public ApiKeyNotifications Notifications { get; set; } = null!;

    /// <summary>Indicates which datasets are available and added by default to the address responses</summary>
    [JsonPropertyName("datasets")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyDatasets>))]
    public ApiKeyDatasets Datasets { get; set; } = null!;

    /// <summary>Automated top-up status</summary>
    [JsonPropertyName("automated_topups")]
    [JsonConverter(typeof(Json.LenientObjectConverter<ApiKeyAutomatedTopup>))]
    public ApiKeyAutomatedTopup AutomatedTopups { get; set; } = null!;

    /// <summary>Current balance purchases attached to key.</summary>
    [JsonPropertyName("current_purchases")]
    [JsonConverter(typeof(Json.LenientListConverter<ApiKeyCurrentPurchase>))]
    public IReadOnlyList<ApiKeyCurrentPurchase> CurrentPurchases { get; set; } = [];

    /// <summary>Accept IP addresses forwarded in the <c>AZ-Source-IP</c> header</summary>
    [JsonPropertyName("ip_forwarding")]
    public bool IpForwarding { get; set; }

    /// <summary>Whether the key is enrolled in the premier support program and monitored closely by our devops team. Read-only; managed by our team.</summary>
    [JsonPropertyName("premier_support")]
    public bool PremierSupport { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
