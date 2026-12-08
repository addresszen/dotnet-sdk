// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>United States CASS Verified Address</summary>
/// <remarks>
/// Address retrieved using CASS compliant address verification process
/// </remarks>
public sealed class UsaCassVerifiedAddress : IUsaVerifyMatchMatch
{
    /// <summary>Primary delivery address</summary>
    [JsonPropertyName("address1")]
    public string Address1 { get; set; } = null!;

    /// <summary>Secondary address information</summary>
    [JsonPropertyName("address2")]
    public string Address2 { get; set; } = null!;

    /// <summary>Additional secondary address information</summary>
    [JsonPropertyName("address3")]
    public string Address3 { get; set; } = null!;

    /// <summary>Area code. Also known as Numbering Plan Area (NPA) https://en.wikipedia.org/wiki/List_of_North_American_Numbering_Plan_area_codes</summary>
    [JsonPropertyName("area_code")]
    public string AreaCode { get; set; } = null!;

    /// <summary>Data required to perform a Carrier Route sort</summary>
    [JsonPropertyName("carrier_route")]
    public string CarrierRoute { get; set; } = null!;

    /// <summary>Character following the 5-digit or 9-digit ZIP Code. Part of the 11-digit barcode</summary>
    [JsonPropertyName("check_digit")]
    public string CheckDigit { get; set; } = null!;

    /// <summary>City name</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>City Abbreviation. Empty string if not present</summary>
    [JsonPropertyName("city_abbreviation")]
    public string CityAbbreviation { get; set; } = null!;

    /// <summary>Identifies the Congressional District. Empty string if not present</summary>
    [JsonPropertyName("congressional_district")]
    public string CongressionalDistrict { get; set; } = null!;

    /// <summary>ISO 3166 country code. Empty string if not present</summary>
    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; } = null!;

    /// <summary>Name of the county</summary>
    [JsonPropertyName("county")]
    public string County { get; set; } = null!;

    /// <summary>Daylight saving time indicator</summary>
    [JsonPropertyName("day_light_savings")]
    public bool DayLightSavings { get; set; }

    /// <summary>Last 2 digits of the primary street address number or Post Office box</summary>
    [JsonPropertyName("delivery_point")]
    public string DeliveryPoint { get; set; } = null!;

    /// <summary>Delivery Point Validation (DPV) Confirmation code. Known values: <c>Y</c>, <c>S</c>, <c>D</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("dpv")]
    public string Dpv { get; set; } = null!;

    /// <summary>Delivery Point Validation (DPV) CMRA code. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("dpv_cmra")]
    public string DpvCmra { get; set; } = null!;

    /// <summary>Delivery Point Validation (DPV) Footnotes. Empty string if not present</summary>
    [JsonPropertyName("dpv_footnotes")]
    public string DpvFootnotes { get; set; } = null!;

    /// <summary>Delivery Point Validation (DPV) NoStat code. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("dpv_no_stat")]
    public string DpvNoStat { get; set; } = null!;

    /// <summary>Delivery Point Validation (DPV) Vacant code. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("dpv_vacant")]
    public string DpvVacant { get; set; } = null!;

    /// <summary>Enhanced Line of Travel. For arranging records in the order that a route is served by a carrier. eLOT sequencing, when combined with Carrier Route codes, may allow Enhanced Carrier Route (ECR) discounts to be claimed.</summary>
    [JsonPropertyName("elot")]
    public string Elot { get; set; } = null!;

    /// <summary>Internal accounting number used by the USPS® when Post Offices or ZIP Codes are discontinued and reassigned. The finance number reflects the geographic grouping of ZIP + 4 areas in which these changes can be made.</summary>
    [JsonPropertyName("finance_number")]
    public string FinanceNumber { get; set; } = null!;

    /// <summary>Federal Information Processing Standard code for a county. Empty string if not present</summary>
    [JsonPropertyName("fips_county_code")]
    public string FipsCountyCode { get; set; } = null!;

    /// <summary>Company name in a business address</summary>
    [JsonPropertyName("firm")]
    public string Firm { get; set; } = null!;

    /// <summary>Letter codes returned by ZIP+4 encoding. Empty string if not present</summary>
    [JsonPropertyName("footnotes")]
    public string Footnotes { get; set; } = null!;

    /// <summary>Indicates whether the address was geocoded</summary>
    [JsonPropertyName("geo_coded")]
    public bool GeoCoded { get; set; }

    /// <summary>Indicates whether a record may benefit from LACS processing. Known values: <c>L</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("lacs_indicator")]
    public string LacsIndicator { get; set; } = null!;

    /// <summary>LACSLink Footnote. Return Code returned by the LACSLink process when an accurate address match could not be made. These codes help identify the type of move and the type of deficiency in the record which prevents a match. Possible values: - 'A' Address matched - '00' No match - '09' The input record matched to a record in the master file, but the old address is a highrise default - '14' The input record matched to a record in the master file. The new address could not be converted to a deliverable address - '92' LACSLink Record: Secondary Number Dropped from Input Address - The input record matched to a master file record, but the input address had a secondary number and the master file record did not. The record is a ZIP + 4 street level or high-rise match - '' Address not submitted to LACSLink lookup Known values: <c>A</c>, <c>00</c>, <c>09</c>, <c>14</c>, <c>92</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("lacs_link_footnote")]
    public string LacsLinkFootnote { get; set; } = null!;

    /// <summary>LACSLink Indicator. Indicates whether the input address matched a record in the LACSLink database. Known values: <c>Y</c>, <c>S</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("lacs_link_indicator")]
    public string LacsLinkIndicator { get; set; } = null!;

    /// <summary>Latitude of the encoded address. Empty string if not present</summary>
    [JsonPropertyName("latitude")]
    public string Latitude { get; set; } = null!;

    /// <summary>Longitude of the encoded address. Empty string if not present</summary>
    [JsonPropertyName("longitude")]
    public string Longitude { get; set; } = null!;

    /// <summary>Information if a Private Mail Box (PMB) is found in an address. Empty string if not present</summary>
    [JsonPropertyName("parsed_pmb_designator")]
    public string ParsedPmbDesignator { get; set; } = null!;

    /// <summary>Private Mail Box (PMB) number, if one is found in an address. Empty string if not present</summary>
    [JsonPropertyName("parsed_pmb_number")]
    public string ParsedPmbNumber { get; set; } = null!;

    /// <summary>Notation following the street name indicating street direction. Empty string if not present</summary>
    [JsonPropertyName("parsed_post_directional")]
    public string ParsedPostDirectional { get; set; } = null!;

    /// <summary>Notation preceding the street name indicating street direction. Empty string if not present</summary>
    [JsonPropertyName("parsed_pre_directional")]
    public string ParsedPreDirectional { get; set; } = null!;

    /// <summary>Number preceding the street name. Empty string if not present</summary>
    [JsonPropertyName("parsed_primary_number")]
    public string ParsedPrimaryNumber { get; set; } = null!;

    /// <summary>Street name. Empty string if not present</summary>
    [JsonPropertyName("parsed_street_name")]
    public string ParsedStreetName { get; set; } = null!;

    /// <summary>Part of the delivery address line following the street name. Empty string if not present</summary>
    [JsonPropertyName("parsed_suffix")]
    public string ParsedSuffix { get; set; } = null!;

    /// <summary>Identification of the secondary address unit. Empty string if not present</summary>
    [JsonPropertyName("parsed_unit_designator")]
    public string ParsedUnitDesignator { get; set; } = null!;

    /// <summary>Apartment or suite number. Empty string if not present</summary>
    [JsonPropertyName("parsed_unit_number")]
    public string ParsedUnitNumber { get; set; } = null!;

    /// <summary>Residential Delivery Indicator (RDI). Indicates whether USPS classifies the delivery point as residential. Empty string if not present</summary>
    [JsonPropertyName("rdi")]
    public string Rdi { get; set; } = null!;

    /// <summary>Type of address record. Known values: <c>C</c>, <c>F</c>, <c>G</c>, <c>H</c>, <c>M</c>, <c>P</c>, <c>R</c>, <c>S</c>, <c>U</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("record_type")]
    public string RecordType { get; set; } = null!;

    /// <summary>Standard two-letter state abbreviation</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = null!;

    /// <summary>Results of the SuiteLink lookup. Known values: <c>""</c>, <c>00</c>, <c>A</c>. Others may appear.</summary>
    [JsonPropertyName("suite_link_footnote")]
    public string SuiteLinkFootnote { get; set; } = null!;

    /// <summary>Time zone. Empty string if not present</summary>
    [JsonPropertyName("time_zone")]
    public string TimeZone { get; set; } = null!;

    /// <summary>Urban name required in the address of all mail being delivered to Puerto Rico. Empty string if not present</summary>
    [JsonPropertyName("urbanization")]
    public string Urbanization { get; set; } = null!;

    /// <summary>5-digit ZIP Code and the four additional digits</summary>
    [JsonPropertyName("zip_code")]
    public string ZipCode { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
