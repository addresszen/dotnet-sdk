// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>No Address Match</summary>
public sealed class UsaVerifyNoMatch : IVerifyResponseResult
{
    /// <summary>Originally submitted query</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Originally submitted city</summary>
    [JsonPropertyName("query_city")]
    public string QueryCity { get; set; } = null!;

    /// <summary>Originally submitted state</summary>
    [JsonPropertyName("query_state")]
    public string QueryState { get; set; } = null!;

    /// <summary>Originally submitted zip_code</summary>
    [JsonPropertyName("query_zip_code")]
    public string QueryZipCode { get; set; } = null!;

    /// <summary>Nearest matching address Always null.</summary>
    [JsonPropertyName("match")]
    public Scalar? Match { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("count")]
    public long Count { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("fit")]
    public double Fit { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    /// <summary>Why the address could not be verified, for people to read. For example <c>Address not found</c>, <c>House number not valid for this street</c>, <c>Invalid city, state or ZIP code</c> or <c>Address could not be parsed</c>.</summary>
    [JsonPropertyName("match_information")]
    public string MatchInformation { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("address_line_one")]
    public string AddressLineOne { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("address_line_two")]
    public string AddressLineTwo { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("zip_code")]
    public string ZipCode { get; set; } = null!;

    /// <summary>Empty if no match Known values: <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
