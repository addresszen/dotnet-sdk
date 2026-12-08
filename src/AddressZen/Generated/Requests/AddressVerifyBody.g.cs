// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON body of <c>AddressVerify</c>.</summary>
public sealed class AddressVerifyBody
{
    /// <summary>Sets the required field.</summary>
    /// <param name="query">Address input to verify.</param>
    public AddressVerifyBody(string query)
    {
        Query = query;
    }

    /// <summary>Address input to verify.</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Specify the ZIP code of an address. The following formats are accepted: <c>88310-5631</c>, <c>883105631</c>, <c>88310</c>.</summary>
    [JsonPropertyName("zip_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ZipCode { get; set; }

    /// <summary>City of an address.</summary>
    [JsonPropertyName("city")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? City { get; set; }

    /// <summary>State of an address. For the US, use the 2-letter state abbreviation.</summary>
    [JsonPropertyName("state")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? State { get; set; }
}
