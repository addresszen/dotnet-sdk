// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Licensee List Response</summary>
public sealed class LicenseesResponse
{
    /// <summary>List of licensees</summary>
    [JsonPropertyName("result")]
    [JsonConverter(typeof(Json.LenientObjectConverter<LicenseesResult>))]
    public LicenseesResult Result { get; set; } = null!;

    /// <summary>Known values: <c>Success</c>. Others may appear.</summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    /// <summary>Known values: <c>2000</c>. Others may appear.</summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
