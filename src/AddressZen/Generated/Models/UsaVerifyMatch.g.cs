// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Address Match</summary>
public sealed class UsaVerifyMatch : IVerifyResponseResult
{
    /// <summary>Submitted query</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Submitted city</summary>
    [JsonPropertyName("query_city")]
    public string QueryCity { get; set; } = null!;

    /// <summary>Submitted state</summary>
    [JsonPropertyName("query_state")]
    public string QueryState { get; set; } = null!;

    /// <summary>Submitted zip_code</summary>
    [JsonPropertyName("query_zip_code")]
    public string QueryZipCode { get; set; } = null!;

    /// <summary>Nearest matching address. A CASS verified address in the United States. Elsewhere, the address in the same format Retrieve Address returns, with the raw dataset record in <c>native</c></summary>
    [JsonPropertyName("match")]
    [JsonConverter(typeof(Json.LenientObjectConverter<IUsaVerifyMatchMatch>))]
    public IUsaVerifyMatchMatch Match { get; set; } = null!;

    /// <summary>The number of addresses we matched to the input. We return the closest match by default.</summary>
    [JsonPropertyName("count")]
    public long Count { get; set; }

    /// <summary>A score represented as a number between 1 and 0. Fit compares the address elements present in your query against the matching address elements. It does not incorporate elements you have not presented in the score. Fit and <c>confidence</c> are usually equal. Base decisions on <c>confidence</c>.</summary>
    [JsonPropertyName("fit")]
    public double Fit { get; set; }

    /// <summary>A confidence score represented as a number between 1 and 0. 1 indicates a full match. 0 indicates no complete matching elements.</summary>
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    /// <summary>Additional information about the match.</summary>
    [JsonPropertyName("match_information")]
    public string MatchInformation { get; set; } = null!;

    /// <summary>Primary delivery address</summary>
    [JsonPropertyName("address_line_one")]
    public string AddressLineOne { get; set; } = null!;

    /// <summary>Secondary address information</summary>
    [JsonPropertyName("address_line_two")]
    public string AddressLineTwo { get; set; } = null!;

    /// <summary>City name</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>State name</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = null!;

    /// <summary>ZIP code</summary>
    [JsonPropertyName("zip_code")]
    public string ZipCode { get; set; } = null!;

    /// <summary>2-letter ISO country code</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
