// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Canada Post Validated Address</summary>
/// <remarks>
/// A Canadian address matched against Canada Post address data, refreshed monthly.
///
/// Conventions:
///
/// - Returned only for a matched address. The record has no stable identifier.
/// - Values are upper case ASCII as Canada Post data spells them. Accents are not returned (<c>MONTREAL</c>), and French street types and directions come back in English form after the street name (<c>NOTRE-DAME ST E</c>).
/// - No field is null. A value not present is an empty string <c>""</c>.
/// - Validation corrects and assigns postal codes, but a matched address with a correct postal code can still carry the municipality as submitted.
/// </remarks>
public sealed class SerpAddress : INativeRecord
{
    /// <summary>Identifies the address as validated against Canada Post data Known values: <c>serp</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Canada</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3-letter country code (ISO 3166-1) Known values: <c>CAN</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2-letter country code (ISO 3166-1) Known values: <c>CA</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Standardised delivery address line: civic number and street (<c>100 QUEEN ST W</c>). A unit number submitted on the first address line stays on this line.</summary>
    [JsonPropertyName("address_line")]
    public string AddressLine { get; set; } = null!;

    /// <summary>Standardised last line: municipality, province code and postal code (<c>TORONTO ON M5H 2N2</c>).</summary>
    [JsonPropertyName("last_line")]
    public string LastLine { get; set; } = null!;

    /// <summary>Municipality.</summary>
    [JsonPropertyName("municipality")]
    public string Municipality { get; set; } = null!;

    /// <summary>Two letter province or territory code (<c>ON</c>).</summary>
    [JsonPropertyName("province_code")]
    public string ProvinceCode { get; set; } = null!;

    /// <summary>Postal code, with a space between the forward sortation area and the local delivery unit (<c>M5H 2N2</c>).</summary>
    [JsonPropertyName("postal_code")]
    public string PostalCode { get; set; } = null!;

    /// <summary>Civic number.</summary>
    [JsonPropertyName("civic_number")]
    public string CivicNumber { get; set; } = null!;

    /// <summary>Unit or suite number.</summary>
    [JsonPropertyName("unit_number")]
    public string UnitNumber { get; set; } = null!;

    /// <summary>Street name.</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>Street type (<c>ST</c>, <c>AVE</c>).</summary>
    [JsonPropertyName("street_type")]
    public string StreetType { get; set; } = null!;

    /// <summary>Street direction following the street name (<c>W</c>).</summary>
    [JsonPropertyName("street_direction")]
    public string StreetDirection { get; set; } = null!;

    /// <summary>What validation changed or added. Empty array <c>[]</c> when nothing changed. Known values: <c>postal_code_assigned</c>, <c>postal_code_corrected</c>, <c>municipality_changed</c>, <c>province_changed</c>, <c>street_corrected</c>. Others may appear.</summary>
    [JsonPropertyName("codes")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Codes { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
