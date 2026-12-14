// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Phone Number Object</summary>
public sealed class PhoneNumber : IPhoneNumberResponseResult
{
    /// <summary><c>true</c>: the number is a valid phone number, described by the other fields Known values: <c>true</c>. Others may appear.</summary>
    [JsonPropertyName("valid")]
    public bool Valid { get; set; }

    /// <summary>Phone number formatted to local standard</summary>
    [JsonPropertyName("national_format")]
    public string NationalFormat { get; set; } = null!;

    /// <summary>Phone number formatted to international standard</summary>
    [JsonPropertyName("international_format")]
    public string InternationalFormat { get; set; } = null!;

    /// <summary>Country code in 3-letter ISO format</summary>
    [JsonPropertyName("iso_country")]
    public string IsoCountry { get; set; } = null!;

    /// <summary>Country code in 2-letter ISO format</summary>
    [JsonPropertyName("iso_country_2")]
    public string IsoCountry2 { get; set; } = null!;

    /// <summary>Full country name</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Representation of current phone carrier information like network code, name, country, network type</summary>
    [JsonPropertyName("current_carrier")]
    [JsonConverter(typeof(Json.LenientObjectConverter<Carrier>))]
    public Carrier? CurrentCarrier { get; set; }

    /// <summary>Representation of original phone carrier information like network code, name, country, network type</summary>
    [JsonPropertyName("original_carrier")]
    [JsonConverter(typeof(Json.LenientObjectConverter<Carrier>))]
    public Carrier? OriginalCarrier { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
