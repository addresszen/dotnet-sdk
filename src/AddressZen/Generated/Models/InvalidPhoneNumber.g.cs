// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Invalid Phone Number Object</summary>
public sealed class InvalidPhoneNumber : IPhoneNumberResponseResult
{
    /// <summary><c>false</c>: the number cannot be parsed or is not a valid phone number. Every other field is null Known values: <c>false</c>. Others may appear.</summary>
    [JsonPropertyName("valid")]
    public bool Valid { get; set; }

    /// <summary>Phone number formatted to local standard Always null.</summary>
    [JsonPropertyName("national_format")]
    public Scalar? NationalFormat { get; set; }

    /// <summary>Phone number formatted to international standard Always null.</summary>
    [JsonPropertyName("international_format")]
    public Scalar? InternationalFormat { get; set; }

    /// <summary>Country code in 3-letter ISO format Always null.</summary>
    [JsonPropertyName("iso_country")]
    public Scalar? IsoCountry { get; set; }

    /// <summary>Country code in 2-letter ISO format Always null.</summary>
    [JsonPropertyName("iso_country_2")]
    public Scalar? IsoCountry2 { get; set; }

    /// <summary>Full country name Always null.</summary>
    [JsonPropertyName("country")]
    public Scalar? Country { get; set; }

    /// <summary>Representation of current phone carrier information like network code, name, country, network type Always null.</summary>
    [JsonPropertyName("current_carrier")]
    public Scalar? CurrentCarrier { get; set; }

    /// <summary>Representation of original phone carrier information like network code, name, country, network type Always null.</summary>
    [JsonPropertyName("original_carrier")]
    public Scalar? OriginalCarrier { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
