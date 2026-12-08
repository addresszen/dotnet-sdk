// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON <c>daily</c> object of <c>UpdateLicensee</c>.</summary>
public sealed class UpdateLicenseeDaily
{
    /// <summary>The maximum number of lookups this licensee can perform in a day. <c>null</c> indicates the limit is not active Set <see cref="Scalar.Null"/> to send <c>null</c>.</summary>
    [JsonPropertyName("limit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Scalar? Limit { get; set; }
}
