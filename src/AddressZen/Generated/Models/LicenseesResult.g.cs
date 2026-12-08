// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>LicenseesResponseResult</summary>
/// <remarks>
/// List of licensees
/// </remarks>
public sealed class LicenseesResult
{
    [JsonPropertyName("licensees")]
    [JsonConverter(typeof(Json.LenientListConverter<Licensee>))]
    public IReadOnlyList<Licensee> Licensees { get; set; } = [];

    /// <summary>Returns true if there are more licensees listed after the maximum number of results as implied by <c>limit</c></summary>
    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
